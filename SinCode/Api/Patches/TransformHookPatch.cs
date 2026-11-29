using System.Reflection.Emit;
using HarmonyLib;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Nodes.CommonUi;
using MegaCrit.Sts2.Core.Random;

namespace Sin.SinCode.Api.Patches;

/// <summary>
/// 在 CardCmd.Transform 循环体内、replacement.AfterThisWasTransformedFrom(original) 之后
/// 通过 Transpiler 入队；原 Task 完成（含全部 VFX、RemoveFromState）后按入队顺序
/// await SinHook.AfterTransform。
/// </summary>
[HarmonyPatch(
    typeof(CardCmd),
    "Transform",
    new Type[] { typeof(IEnumerable<CardTransformation>), typeof(Rng), typeof(CardPreviewStyle) }
)]
public static class TransformHookPatch
{
    private readonly record struct Entry(
        ICombatState CombatState,
        CardModel Original,
        CardModel Replacement
    );

    private static readonly AsyncLocal<Stack<Queue<Entry>>?> _stack = new();

    private static int _debugBudget = 200;

    // ── 统一日志出口：全部走 MainFile.Logger ───────────────────────────────
    private static void Debug(string message)
    {
        if (_debugBudget <= 0)
            return;
        _debugBudget--;
        MainFile.Logger.Info(message);
    }

    private static void LogError(string message)
    {
        MainFile.Logger.Error(message);
    }

    // ── Prefix：推入本层 Transform 的 Queue ───────────────────────────────
    [HarmonyPrefix]
    private static void Prefix()
    {
        var stack = _stack.Value;
        if (stack == null)
        {
            stack = new Stack<Queue<Entry>>();
            _stack.Value = stack;
        }
        stack.Push(new Queue<Entry>());
        Debug($"Prefix push. depth={stack.Count}");
    }

    // ── Postfix：await 原 Task 后 Pop 并 flush ─────────────────────────────
    [HarmonyPostfix]
    private static async void Postfix(Task<IEnumerable<CardPileAddResult>> __result)
    {
        if (__result != null)
        {
            try
            {
                await __result;
            }
            catch (Exception e)
            {
                LogError("Transform task faulted, dropping queued hooks.\n" + e);
                // 即便失败也要清理本层 Queue，避免污染后续 Transform。
                TryPopQueue();
                return;
            }
        }

        var queue = TryPopQueue();
        if (queue == null || queue.Count == 0)
        {
            Debug("Postfix done. no hooks queued.");
            return;
        }

        Debug($"Postfix flushing. queued={queue.Count}");
        while (queue.Count > 0)
        {
            var entry = queue.Dequeue();
            if (entry.Original == null || entry.Replacement == null)
                continue;
            try
            {
                await SinHook.AfterTransform(entry.CombatState, entry.Original, entry.Replacement);
            }
            catch (Exception e)
            {
                LogError(
                    $"AfterTransform hook failed "
                        + $"original={entry.Original.Id.Entry} replacement={entry.Replacement.Id.Entry}: {e}"
                );
            }
        }
        Debug("Postfix flush complete.");
    }

    private static Queue<Entry>? TryPopQueue()
    {
        var stack = _stack.Value;
        if (stack == null || stack.Count == 0)
            return null;
        var queue = stack.Pop();
        if (stack.Count == 0)
            _stack.Value = null;
        return queue;
    }

    // ── Enqueue：供 Transpiler 调用 ─────────────────────────────────────────
    /// <summary>
    /// 参数顺序与 IL 栈 [replacement(this), original(arg)] 一致。
    /// 过滤逻辑复刻原 Postfix（pile 类型白名单），未通过则不入队。
    /// </summary>
    public static void Enqueue(CardModel replacement, CardModel original)
    {
        var stack = _stack.Value;
        if (stack == null || stack.Count == 0)
            return;
        var queue = stack.Peek();

        var pile = replacement?.Pile;
        if (pile == null)
            return;

        var pileType = pile.Type;
        if ((int)pileType == 6 || !pileType.IsCombatPile())
        {
            Debug($"Enqueue skip: not combat pile. type={pileType}");
            return;
        }
        if (
            (int)pileType != 1
            && (int)pileType != 2
            && (int)pileType != 3
            && (int)pileType != 4
            && (int)pileType != 5
        )
        {
            Debug($"Enqueue skip: pileType not in whitelist. type={pileType}");
            return;
        }

        var combatState =
            replacement!.CombatState
            ?? original?.CombatState
            ?? replacement.Owner?.Creature?.CombatState
            ?? original?.Owner?.Creature?.CombatState;
        if (combatState == null)
        {
            Debug(
                $"Enqueue skip: combatState null. original={original?.Id.Entry ?? "null"} replacement={replacement.Id.Entry}"
            );
            return;
        }

        queue.Enqueue(new Entry(combatState, original!, replacement));
        Debug(
            $"Enqueue. depth={queue.Count} original={original!.Id.Entry} replacement={replacement.Id.Entry} pile={pileType}"
        );
    }

    // ── Transpiler：在 callvirt 之前插入入队序列 ────────────────────────────
    [HarmonyTranspiler]
    private static IEnumerable<CodeInstruction> Transpiler(
        IEnumerable<CodeInstruction> instructions,
        ILGenerator il
    )
    {
        var target = AccessTools.Method(
            typeof(CardModel),
            nameof(CardModel.AfterThisWasTransformedFrom)
        );
        if (target == null)
        {
            LogError("Transpiler: CardModel.AfterThisWasTransformedFrom not found");
            return instructions;
        }
        var enqueue = AccessTools.Method(typeof(TransformHookPatch), nameof(Enqueue));
        if (enqueue == null)
        {
            LogError("Transpiler: TransformHookPatch.Enqueue not found");
            return instructions;
        }

        var list = instructions.ToList();
        var tmpRepl = il.DeclareLocal(typeof(CardModel));
        var tmpOrig = il.DeclareLocal(typeof(CardModel));

        var hits = 0;
        for (var i = 0; i < list.Count; i++)
        {
            var ci = list[i];
            if (ci.opcode != OpCodes.Callvirt || !Equals(ci.operand, target))
                continue;

            // 插入点：callvirt 之前。栈状态 [replacement, original]（底→顶）。
            //   Stloc tmpOrig    ; 弹 original，栈 [replacement]
            //   Stloc tmpRepl    ; 弹 replacement，栈 []
            //   Ldloc tmpRepl    ; 栈 [replacement]        —— Enqueue 第 1 参
            //   Ldloc tmpOrig    ; 栈 [replacement, original] —— Enqueue 第 2 参
            //   Call Enqueue     ; 弹两参，栈 []
            //   Ldloc tmpRepl    ; 栈 [replacement]        —— 恢复 callvirt 的 this
            //   Ldloc tmpOrig    ; 栈 [replacement, original] —— 恢复 callvirt 的 arg
            //   …callvirt 正常执行…
            var insert = new List<CodeInstruction>
            {
                new(OpCodes.Stloc, tmpOrig),
                new(OpCodes.Stloc, tmpRepl),
                new(OpCodes.Ldloc, tmpRepl),
                new(OpCodes.Ldloc, tmpOrig),
                new(OpCodes.Call, enqueue),
                new(OpCodes.Ldloc, tmpRepl),
                new(OpCodes.Ldloc, tmpOrig),
            };
            list.InsertRange(i, insert);
            i += insert.Count;
            hits++;
        }
        Debug($"Transpiler done. callvirt hits={hits}");
        return list;
    }
}
