using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using Sin.SinCode.Api.Powers;
using STS2RitsuLib.Combat.SecondaryResources;

namespace Sin.SinCode.Powers;

public class LiberationPower : SinPower, ISecondaryResourceHookListener
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;

    protected override object InitInternalData() => new Data();

    public void AppendCards(IEnumerable<CardModel> cards)
    {
        GetInternalData<Data>().Cards = [.. GetInternalData<Data>().Cards, .. cards];
    }

    public override async Task AfterCardPlayed(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        var card = cardPlay.Card;
        if (!ShouldModifyCost(card))
        {
            return;
        }
        GetInternalData<Data>().Cards.Remove(card);
        var pile = card.Pile;
        if (pile == null || pile.Type == PileType.None)
        {
            return;
        }
        var result = await CardCmd.TransformToRandom(
            card,
            card.Owner.RunState.Rng.CombatCardGeneration
        );
        CardCmd.Upgrade(result.cardAdded);
        await CardPileCmd.Add(result.cardAdded, PileType.Discard);
    }

    public override bool TryModifyEnergyCostInCombatLate(
        CardModel card,
        decimal originalCost,
        out decimal modifiedCost
    )
    {
        modifiedCost = originalCost;
        if (!ShouldModifyCost(card))
            return false;
        modifiedCost = 0;
        return true;
    }

    private bool ShouldModifyCost(CardModel card) => GetInternalData<Data>().Cards.Contains(card);

    public override bool TryModifyStarCost(
        CardModel card,
        decimal originalCost,
        out decimal modifiedCost
    )
    {
        modifiedCost = originalCost;
        if (!ShouldModifyCost(card))
            return false;
        modifiedCost = 0;
        return true;
    }

    public decimal ModifySecondaryResourceCostLate(
        SecondaryResourceCostContext context,
        decimal cost
    )
    {
        return !ShouldModifyCost(context.Card) ? cost : 0;
    }

    public override async Task AfterSideTurnEnd(
        PlayerChoiceContext choiceContext,
        CombatSide side,
        IEnumerable<Creature> participants
    )
    {
        if (side == CombatSide.Player)
        {
            await PowerCmd.Decrement(this);
        }
    }

    public override Task AfterPowerAmountChanged(
        PlayerChoiceContext choiceContext,
        PowerModel power,
        decimal amount,
        Creature? applier,
        CardModel? cardSource
    )
    {
        var player = Owner.Player;
        if (power != this || amount <= 0 || player == null)
        {
            return Task.CompletedTask;
        }
        AppendCards(PileType.Hand.GetPile(player).Cards);
        return Task.CompletedTask;
    }

    private class Data
    {
        public List<CardModel> Cards = [];
    }
}
