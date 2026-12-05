using HarmonyLib;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Relics;

namespace Sin.SinCode.Api.Patches;

[HarmonyPatch(
    typeof(RelicCmd),
    nameof(RelicCmd.Obtain),
    new[] { typeof(RelicModel), typeof(Player), typeof(int) }
)]
public static class DragonFruitAfterObtainedPatch
{
    [HarmonyPostfix]
    public static async void Postfix(Task<RelicModel> __result, Player player)
    {
        try
        {
            if (__result == null)
                return;

            var obtained = await __result;
            if (obtained is not DragonFruit || player.Character is not Characters.Sin)
                return;

            var candidates = ModelDb
                .AllRelics.Where(r =>
                    r.Rarity == RelicRarity.Shop
                    && r is not DragonFruit
                    && player.UnlockState.Relics.Contains(r)
                    && !player.Relics.Contains(r)
                )
                .ToList();

            if (candidates.Count == 0)
                return;

            var relicTarget = player.CombatRelicGeneration().NextItem(candidates);
            if (relicTarget == null)
                return;

            var replacement = relicTarget.ToMutable();
            await RelicCmd.Replace(obtained, replacement);
            MainFile.Logger.Info(
                $"DragonFruit replaced for Sin: {obtained.Id.Entry} -> {replacement.Id.Entry}"
            );
        }
        catch (Exception e)
        {
            MainFile.Logger.Error("DragonFruit replacement failed: " + e);
        }
    }
}
