using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;
using Sin.SinCode.Api.Powers;

namespace Sin.SinCode.Powers;

public class SteadyAimPower : SinPower
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;

    protected override object? InitInternalData() => new Data();

    public override decimal ModifyDamageMultiplicative(
        Creature? target,
        decimal amount,
        ValueProp props,
        Creature? dealer,
        CardModel? cardSource,
        CardPlay? cardPlay
    )
    {
        if (
            cardSource == null
            || !props.IsPoweredAttack()
            || cardSource.Owner.Creature != Owner
            || cardSource.Type != CardType.Attack
            || GetInternalData<Data>().CardsPlayed
        )
        {
            return 1;
        }

        return 1 + (decimal)Amount / 100;
    }

    public override Task AfterCardPlayed(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        var card = cardPlay.Card;
        if (
            card.Owner.Creature != Owner
            || card.Type != CardType.Attack
            || GetInternalData<Data>().CardsPlayed
        )
        {
            return Task.CompletedTask;
        }

        GetInternalData<Data>().CardsPlayed = true;
        return Task.CompletedTask;
    }

    public override Task AfterPlayerTurnStart(PlayerChoiceContext choiceContext, Player player)
    {
        if (player.Creature != Owner)
        {
            return Task.CompletedTask;
        }

        GetInternalData<Data>().CardsPlayed = false;
        return Task.CompletedTask;
    }

    private class Data
    {
        public bool CardsPlayed;
    }
}
