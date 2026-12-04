using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Rooms;
using Sin.SinCode.Api.Relics;

namespace Sin.SinCode.Relics;

public class ModularPotionSlot : SinRelic
{
    private const string Potion = "Potion";
    public override RelicRarity Rarity => RelicRarity.Shop;
    protected override IEnumerable<DynamicVar> CanonicalVars => [new GoldVar(30), new(Potion, 1)];

    public override async Task AfterRoomEntered(AbstractRoom room)
    {
        if (room.RoomType != RoomType.Shop)
        {
            return;
        }

        await PlayerCmd.LoseGold(DynamicVars.Gold.BaseValue, Owner);
        await PlayerCmd.GainMaxPotionCount(DynamicVars[Potion].IntValue, Owner);
    }
}
