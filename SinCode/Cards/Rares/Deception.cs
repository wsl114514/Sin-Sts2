using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Factories;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using Sin.SinCode.Api.Cards;
using Sin.SinCode.Characters;

namespace Sin.SinCode.Cards.Rares;

public class Deception() : SinCard(1, CardType.Skill, CardRarity.Rare, TargetType.Self)
{
    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        var allCards = ModelDb
            .AllCardPools.Where(p => p is not SinCardPool)
            .SelectMany(p =>
                p.GetUnlockedCards(Owner.UnlockState, Owner.RunState.CardMultiplayerConstraint)
            )
            .Where(c => c.Keywords.Contains(CardKeyword.Exhaust))
            .ToList();
        var cards = CardFactory
            .GetDistinctForCombat(
                Owner,
                allCards,
                DynamicVars.Cards.IntValue,
                Owner.RunState.Rng.CombatCardGeneration
            )
            .ToList();
        var card = await CardSelectCmd.FromChooseACardScreen(choiceContext, cards, Owner);
        if (card == null)
        {
            return;
        }
        if (IsUpgraded)
        {
            card.SetToFreeThisTurn();
        }
        await CardPileCmd.AddGeneratedCardToCombat(card, PileType.Hand, Owner);
    }

    protected override IEnumerable<DynamicVar> CanonicalVars => [new CardsVar(3)];
}
