using BaseLib.Abstracts;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using Sin.SinCode.Api.Powers;

namespace Sin.SinCode.Powers;

public class InterestPower : SinPower, IHasSecondAmount
{
    private const string GoldKey = "GoldAmount";
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;
    public override PowerInstanceType InstanceType => PowerInstanceType.Instanced;
    protected override IEnumerable<DynamicVar> CanonicalVars => [new(GoldKey, 20)];

    public int GoldAmount
    {
        get => DynamicVars[GoldKey].IntValue;
        set
        {
            DynamicVars[GoldKey].BaseValue = value;
            InvokeDisplayAmountChanged();
        }
    }

    public override async Task AfterPlayerTurnStart(
        PlayerChoiceContext choiceContext,
        Player player
    )
    {
        if (player.Creature != Owner)
        {
            return;
        }

        await PlayerCmd.GainGold(GoldAmount, player);
        await PowerCmd.Decrement(this);
    }

    public string GetSecondAmount() => $"{GoldAmount}";
}
