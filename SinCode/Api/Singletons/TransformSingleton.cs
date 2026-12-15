using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Factories;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using Sin.SinCode.Characters;
using STS2RitsuLib.Interop.AutoRegistration;
using STS2RitsuLib.Models;

namespace Sin.SinCode.Api.Singletons;

[RegisterSingleton]
public class TransformSingleton() : HookedSingletonModel(hookType: HookType.Combat)
{
    public override async Task AfterCardPlayed(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        var card = cardPlay.Card;
        if (
            !cardPlay.IsLastInSeries
            || !card.Keywords.Contains(SinKeywords.Transform)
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

        var rng = card.Owner.RunState.Rng.CombatCardSelection;

        var result = card.Type is CardType.Curse or CardType.Status
            ? CardFactory.CreateRandomCardForTransform(
                card,
                ModelDb.CardPool<SinCardPool>().AllCards,
                true,
                rng
            )
            : CardFactory.CreateRandomCardForTransform(card, true, rng);

        result.AddKeyword(SinKeywords.Transform);

        var targetUpgrades = Math.Min(
            upgradeAmount,
            Math.Max(0, result.MaxUpgradeLevel - result.CurrentUpgradeLevel)
        );
        for (var i = 0; i < targetUpgrades; i++)
        {
            result.UpgradeInternal();
        }

        var transformed = await CardCmd.Transform(card, result);
        var finalCard = transformed?.cardAdded ?? result;
        if (finalCard.Pile?.Type != PileType.Discard)
        {
            await CardPileCmd.Add(finalCard, PileType.Discard);
        }
    }
}
