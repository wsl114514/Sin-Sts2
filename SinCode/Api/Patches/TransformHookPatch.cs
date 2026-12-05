using HarmonyLib;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Nodes.CommonUi;
using MegaCrit.Sts2.Core.Random;

namespace Sin.SinCode.Api.Patches;

[HarmonyPatch(
    typeof(CardCmd),
    "Transform",
    new[] { typeof(IEnumerable<CardTransformation>), typeof(Rng), typeof(CardPreviewStyle) }
)]
public static class TransformHookPatch
{
    private readonly record struct Entry(
        ICombatState CombatState,
        CardModel Original,
        CardModel Replacement
    );

    private static readonly AsyncLocal<Stack<Queue<Entry>>?> Stack = new();

    private static int _debugBudget = 200;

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

    [HarmonyPrefix]
    private static void Prefix()
    {
        var stack = Stack.Value;
        if (stack == null)
        {
            stack = new Stack<Queue<Entry>>();
            Stack.Value = stack;
        }
        stack.Push(new Queue<Entry>());
        Debug($"Prefix push. depth={stack.Count}");
    }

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
        var stack = Stack.Value;
        if (stack == null || stack.Count == 0)
            return null;
        var queue = stack.Pop();
        if (stack.Count == 0)
            Stack.Value = null;
        return queue;
    }

    public static void Enqueue(CardModel replacement, CardModel original)
    {
        var stack = Stack.Value;
        if (stack == null || stack.Count == 0)
            return;
        var queue = stack.Peek();

        var pile = replacement?.Pile;
        if (pile == null)
        {
            Debug("Enqueue skip: pile null.");
            return;
        }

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
}

[HarmonyPatch(typeof(CardModel), nameof(CardModel.AfterThisWasTransformedFrom))]
internal static class TransformEnqueuePatch
{
    [HarmonyPostfix]
    private static void Postfix(CardModel __instance, CardModel card)
    {
        TransformHookPatch.Enqueue(__instance, card);
    }
}
