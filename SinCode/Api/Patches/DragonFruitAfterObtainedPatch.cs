using HarmonyLib;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Relics;

namespace Sin.SinCode.Api.Patches;

[HarmonyPatch(typeof(RelicCmd), nameof(RelicCmd.Obtain))]
public static class DragonFruitAfterObtainedPatch
{
    [HarmonyPrefix]
    public static void Prefix(ref RelicModel relic, Player player)
    {
        if (relic is not DragonFruit || player.Character is not Characters.Sin)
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

        var rng = player.CombatRelicGeneration();
        var relicTarget = rng.NextItem(candidates);
        if (relicTarget == null)
            return;

        relic = relicTarget.ToMutable();
    }
}
