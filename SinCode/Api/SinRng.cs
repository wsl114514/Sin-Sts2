using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Random;
using STS2RitsuLib;

namespace Sin.SinCode.Api;

public static class SinRng
{
    public static Rng CombatPowerSelection(this Player player) =>
        RitsuLibFramework.GetModPlayerRng(player, MainFile.ModId, "CombatPowerSelection");

    public static Rng CombatPowerGeneration(this Player player) =>
        RitsuLibFramework.GetModPlayerRng(player, MainFile.ModId, "CombatPowerGeneration");

    public static Rng CombatRelicGeneration(this Player player) =>
        RitsuLibFramework.GetModPlayerRng(player, MainFile.ModId, "CombatRelicGeneration");

    public static Rng RelicGeneration(this Player player) =>
        RitsuLibFramework.GetModPlayerRng(player, MainFile.ModId, "RelicGeneration");

    public static Rng PotionGeneration(this Player player) =>
        RitsuLibFramework.GetModPlayerRng(player, MainFile.ModId, "PotionGeneration");

    public static Rng CombatGambling(this Player player) =>
        RitsuLibFramework.GetModPlayerRng(player, MainFile.ModId, "CombatGambling");

    public static Rng CombatDamage(this Player player) =>
        RitsuLibFramework.GetModPlayerRng(player, MainFile.ModId, "CombatDamage");
}
