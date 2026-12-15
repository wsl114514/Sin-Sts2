using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using STS2RitsuLib.Interop.AutoRegistration;
using STS2RitsuLib.Models;

namespace Sin.SinCode.Api.Singletons;

[RegisterSingleton]
public class TransformAncientSingleton() : HookedSingletonModel(hookType: HookType.Combat)
{
    public override async Task AfterCardPlayed(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        var card = cardPlay.Card;
        if (
            !cardPlay.IsLastInSeries
            || !card.Keywords.Contains(SinKeywords.TransformAncient)
            || card.Type == CardType.Power
        )
        {
            return;
        }

        if (
            CombatManager.Instance.IsOverOrEnding
            || card.HasBeenRemovedFromState
            || card.Pile == null
            || !card.Pile.Type.IsCombatPile()
            || !card.IsTransformable
        )
        {
            return;
        }

        if (card.Pile.Type == PileType.Play)
        {
            await CardPileCmd.Add(card, PileType.Discard);
            if (
                CombatManager.Instance.IsOverOrEnding
                || card.HasBeenRemovedFromState
                || card.Pile == null
                || !card.Pile.Type.IsCombatPile()
                || !card.IsTransformable
            )
            {
                return;
            }
        }

        var upgradeAmount = card.CurrentUpgradeLevel;
        var energy = card.EnergyCost.GetResolved();

        var rng = card.Owner.RunState.Rng.CombatCardSelection;
        var result = rng.NextItem(
            ModelDb.AllCards.Where(cardModel =>
                cardModel is { Rarity: CardRarity.Ancient, Type: CardType.Attack or CardType.Skill }
            )
        );
        if (result == null)
        {
            return;
        }

        result = result.ToMutable();
        CombatState!.AddCard(result, card.Owner);
        result.AddKeyword(SinKeywords.TransformAncient);

        var targetUpgrades = Math.Min(
            upgradeAmount,
            Math.Max(0, result.MaxUpgradeLevel - result.CurrentUpgradeLevel)
        );
        for (var i = 0; i < targetUpgrades; i++)
        {
            result.UpgradeInternal();
        }

        result.EnergyCost.SetThisCombat(energy);

        var transformed = await CardCmd.Transform(card, result);
        var finalCard = transformed?.cardAdded ?? result;
        if (finalCard.Pile?.Type != PileType.Discard)
        {
            await CardPileCmd.Add(finalCard, PileType.Discard);
        }
    }
}
