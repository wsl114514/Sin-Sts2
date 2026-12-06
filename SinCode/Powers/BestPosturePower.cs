using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using Sin.SinCode.Api.Powers;

namespace Sin.SinCode.Powers;

public class BestPosturePower : SinPower
{
    private const string Threshold = "Threshold";
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;

    protected override object? InitInternalData() => new Data();

    protected override IEnumerable<DynamicVar> CanonicalVars => [new(Threshold, 4)];

    public override async Task AfterPowerAmountChanged(
        PlayerChoiceContext choiceContext,
        PowerModel power,
        decimal amount,
        Creature? applier,
        CardModel? cardSource
    )
    {
        if (power.Owner != Owner || power.Type != PowerType.Buff)
        {
            return;
        }

        var data = GetInternalData<Data>();
        if (data.PowerGot < DynamicVars[Threshold].BaseValue - 1)
        {
            data.PowerGot++;
            return;
        }
        data.PowerGot = 0;
        var player = Owner.Player;
        if (player == null)
        {
            return;
        }

        await CardPileCmd.Draw(choiceContext, player);
    }

    private class Data
    {
        public int PowerGot;
    }
}
