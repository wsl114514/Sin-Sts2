using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Random;
using STS2RitsuLib;

namespace Sin.SinCode.Api;

public static class SinRng
{
    public static Rng CombatPowerSelection(this Player player) =>
        RitsuLibFramework.GetModPlayerRng(player, MainFile.ModId, "CombatPowerSelection");

    public static Rng CombatPowerGeneration(this Player player) =>
        RitsuLibFramework.GetModPlayerRng(player, MainFile.ModId, "CombatPowerSelection");

    public static Rng CombatRelicGeneration(this Player player) =>
        RitsuLibFramework.GetModPlayerRng(player, MainFile.ModId, "CombatRelicSelection");

    public static Rng CombatGambling(this Player player) =>
        RitsuLibFramework.GetModPlayerRng(player, MainFile.ModId, "CombatGambling");

    public static Rng CombatDamage(this Player player) =>
        RitsuLibFramework.GetModPlayerRng(player, MainFile.ModId, "CombatDamage");
}
