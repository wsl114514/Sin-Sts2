using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Relics;
using STS2RitsuLib.Patching.Models;

namespace Sin.SinCode.Api.Patches;

public class DragonFruitAfterObtainedPatch : IPatchMethod
{
    public static string PatchId => "dragon_fruit";
    public static string Description => "remove dragon fruit and give another relic";

    public static ModPatchTarget[] GetTargets() => [new(typeof(RelicCmd), nameof(RelicCmd.Obtain))];

    static void Prefix(ref RelicModel relic, Player player)
    {
        if (relic is not DragonFruit || player.Character is not Characters.Sin)
        {
            return;
        }
        var rng = player.RunState.Rng.CombatOrbGeneration;
        var relicTarget = rng.NextItem(
            ModelDb.AllRelics.Where(r =>
                r.Rarity == RelicRarity.Shop
                && r is not DragonFruit
                && player.UnlockState.Relics.Contains(r)
            )
        );
        if (relicTarget == null)
        {
            return;
        }
        relic = relicTarget.ToMutable();
    }
}
