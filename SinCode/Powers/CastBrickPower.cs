using BaseLib.Abstracts;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using Sin.SinCode.Api.Interfaces;
using Sin.SinCode.Api.Powers;

namespace Sin.SinCode.Powers;

public class CastBrickPower : SinPower, IHasSecondAmount, IAfterTransform
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;
    public override PowerInstanceType InstanceType => PowerInstanceType.Instanced;

    protected override object InitInternalData() => new Data();

    private const string CardsLimit = "CardsLimit";
    protected override IEnumerable<DynamicVar> CanonicalVars => [new(CardsLimit, 8)];

    private async Task AddCount()
    {
        var player = Owner.Player;
        if (player == null)
        {
            return;
        }
        var data = GetInternalData<Data>();
        data.CardsCountExhaustedOrTransformed++;
        var value = DynamicVars[CardsLimit].BaseValue;
        while (data.CardsCountExhaustedOrTransformed >= value)
        {
            data.CardsCountExhaustedOrTransformed -= value;
            await PlayerCmd.GainEnergy(Amount, player);
        }
        InvokeDisplayAmountChanged();
    }

    public string GetSecondAmount() =>
        $"{GetInternalData<Data>().CardsCountExhaustedOrTransformed}";

    public override async Task AfterCardExhausted(
        PlayerChoiceContext choiceContext,
        CardModel card,
        bool causedByEthereal
    )
    {
        if (card.Owner.Creature != Owner)
        {
            return;
        }
        await AddCount();
    }

    private class Data
    {
        public decimal CardsCountExhaustedOrTransformed;
    }

    public async Task AfterTransform(CardModel original, CardModel transformed)
    {
        if (transformed.Owner.Creature != Owner)
        {
            return;
        }
        await AddCount();
    }
}
