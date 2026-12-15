using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using Sin.SinCode.Api.Cards;

namespace Sin.SinCode.Cards.Rares;

public class DesperateEscape() : SinCard(2, CardType.Skill, CardRarity.Rare, TargetType.Self)
{
    public override IEnumerable<CardKeyword> CanonicalKeywords => [CardKeyword.Exhaust];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        var handCards = PileType.Hand.GetPile(Owner).Cards.ToList();
        foreach (var card in handCards)
        {
            if (CombatManager.Instance.IsOverOrEnding || Owner.Creature.IsDead)
            {
                break;
            }
            if (card.HasBeenRemovedFromState || card.Pile == null || !card.Pile.Type.IsCombatPile())
            {
                continue;
            }
            await CardCmd.AutoPlay(choiceContext, card, null);
            if (
                CombatManager.Instance.IsOverOrEnding
                || Owner.Creature.IsDead
                || card.HasBeenRemovedFromState
                || card.Pile == null
                || !card.Pile.Type.IsCombatPile()
                || card.Pile.Type == PileType.Exhaust
            )
            {
                continue;
            }
            await CardCmd.Exhaust(choiceContext, card);
        }
    }

    protected override void OnUpgrade()
    {
        RemoveKeyword(CardKeyword.Exhaust);
    }
}
