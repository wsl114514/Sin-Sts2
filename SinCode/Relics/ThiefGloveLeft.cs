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

public class ThiefGloveLeft : SinRelic
{
    private const string Increase = "Increase";
    public override RelicRarity Rarity => RelicRarity.Uncommon;
    protected override IEnumerable<DynamicVar> CanonicalVars => [new(Increase, 50)];

    protected override bool IsAllowedInternal(IRunState runState)
    {
        if (IsLateInAct3(runState))
        {
            return runState.GameMode != GameMode.Blitz;
        }
        return true;
    }

    public override async Task AfterRoomEntered(AbstractRoom room)
    {
        if (room.RoomType != RoomType.Shop)
        {
            return;
        }

        var relics = ModelDb.AllRelics.Where(c =>
            c.Rarity == RelicRarity.Shop
            && Owner.UnlockState.Relics.Contains(c)
            && !Owner.Relics.Contains(c)
        );
        var relic = Owner.RelicGeneration().NextItem(relics);
        if (relic == null)
        {
            return;
        }

        await RelicCmd.Obtain(relic.ToMutable(), Owner);
    }

    public override decimal ModifyMerchantPrice(
        Player player,
        MerchantEntry entry,
        decimal originalPrice
    )
    {
        if (player != Owner || entry is not MerchantRelicEntry)
        {
            return originalPrice;
        }
        return originalPrice * (1 + DynamicVars[Increase].BaseValue / 100);
    }
}
