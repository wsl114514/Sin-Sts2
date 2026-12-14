using BaseLib.Utils;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Factories;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.CardPools;
using MegaCrit.Sts2.Core.ValueProps;
using Sin.SinCode.Api.Cards;
using STS2RitsuLib.Interop.AutoRegistration;

namespace Sin.SinCode.Cards.Basics;

[RegisterCharacterStarterCard(typeof(Characters.Sin), Order = 3)]
public class Target() : SinCard(1, CardType.Skill, CardRarity.Basic, TargetType.Self)
{
    protected override IEnumerable<DynamicVar> CanonicalVars => [new BlockVar(5, ValueProp.Move)];
    public override bool GainsBlock => true;

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await CommonActions.CardBlock(this, cardPlay);
        var card = await CommonActions.SelectSingleCard(
            this,
            SelectionScreenPrompt,
            choiceContext,
            PileType.Hand
        );
        if (card == null)
        {
            return;
        }

        await CardCmd.AutoPlay(choiceContext, card, null);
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

        var rng = Owner.RunState.Rng.CombatCardGeneration;
        if (card.Type is CardType.Attack or CardType.Skill)
        {
            var pool =
                card.Type == CardType.Quest
                || card.Rarity is CardRarity.Event or CardRarity.Ancient or CardRarity.Token
                    ? ModelDb.CardPool<ColorlessCardPool>()
                    : card.Pool;
            var candidates = pool.GetUnlockedCards(
                    Owner.UnlockState,
                    Owner.RunState.CardMultiplayerConstraint
                )
                .Where(c =>
                    c.Type == card.Type
                    && c.Id != card.Id
                    && c.Rarity is CardRarity.Common or CardRarity.Uncommon or CardRarity.Rare
                    && c.CanBeGeneratedInCombat
                    && c.IsAllowedInRun(Owner.RunState)
                )
                .ToList();
            if (candidates.Count > 0)
            {
                var result = CardFactory.CreateRandomCardForTransform(card, candidates, true, rng);
                await CardCmd.Transform(card, result);
                return;
            }
        }

        await CardCmd.Transform([new CardTransformation(card)], rng);
    }

    protected override void OnUpgrade()
    {
        DynamicVars.Block.UpgradeValueBy(3);
    }
}
