using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Merchant;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Rooms;
using MegaCrit.Sts2.Core.Runs;
using Sin.SinCode.Api;
using Sin.SinCode.Api.Relics;

namespace Sin.SinCode.Relics;

public class ThiefGloveRight : SinRelic
{
    private const string Increase = "Increase";
    private const string Potion = "Potion";
    public override RelicRarity Rarity => RelicRarity.Uncommon;

    protected override IEnumerable<DynamicVar> CanonicalVars => [new(Increase, 25), new(Potion, 1)];

    protected override bool IsAllowedInternal(IRunState runState)
    {
        if (IsLateInAct3(runState))
        {
            return runState.GameMode != GameMode.Blitz;
        }
        return true;
    }

    public override async Task AfterObtained()
    {
        await PlayerCmd.GainMaxPotionCount(DynamicVars[Potion].IntValue, Owner);
    }

    public override async Task AfterRoomEntered(AbstractRoom room)
    {
        if (room.RoomType != RoomType.Shop)
        {
            return;
        }

        var potions = ModelDb.AllPotions.Where(c => Owner.UnlockState.Potions.Contains(c));
        var potion = Owner.PotionGeneration().NextItem(potions);
        if (potion == null)
        {
            return;
        }
        await PotionCmd.TryToProcure(potion.ToMutable(), Owner);
    }

    public override decimal ModifyMerchantPrice(
        Player player,
        MerchantEntry entry,
        decimal originalPrice
    )
    {
        if (player != Owner || entry is not MerchantPotionEntry)
        {
            return originalPrice;
        }
        return originalPrice * (1 + DynamicVars[Increase].BaseValue / 100);
    }
}
