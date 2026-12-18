using BaseLib.Extensions;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.CardSelection;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Factories;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.CardPools;
using MegaCrit.Sts2.Core.Models.Powers;
using Sin.SinCode.Api;
using Sin.SinCode.Api.Cards;

namespace Sin.SinCode.Cards.Rares;

public class Scorn() : SinCard(0, CardType.Skill, CardRarity.Rare, TargetType.Self)
{
    private const string TransformCountKey = "TransformCount";

    protected override IEnumerable<DynamicVar> CanonicalVars =>
        [
            new EnergyVar(2),
            new CardsVar(2),
            new(TransformCountKey, 2),
            new PowerVar<StrengthPower>(1),
        ];

    public override IEnumerable<CardKeyword> CanonicalKeywords => [SinKeywords.Transform];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await PlayerCmd.GainEnergy(DynamicVars.Energy.IntValue, Owner);
        await CardPileCmd.Draw(choiceContext, DynamicVars.Cards.IntValue, Owner);

        var selected = (
            await CommonActions.SelectCards(
                this,
                CardSelectorPrefs.TransformSelectionPrompt,
                choiceContext,
                PileType.Hand,
                c => c.IsTransformable,
                count: DynamicVars[TransformCountKey].IntValue
            )
        ).ToList();

        if (selected.Count > 0)
        {
            var rng = Owner.RunState.Rng.CombatCardGeneration;
            var colorlessCards = ModelDb
                .CardPool<ColorlessCardPool>()
                .GetUnlockedCards(Owner.UnlockState, Owner.RunState.CardMultiplayerConstraint)
                .ToList();
            var transformations = selected
                .Select(c => new CardTransformation(
                    c,
                    CardFactory.CreateRandomCardForTransform(c, colorlessCards, true, rng)
                ))
                .ToList();
            await CardCmd.Transform(transformations, rng);
        }

        await PowerCmd.Apply<StrengthPower>(
            choiceContext,
            CombatState!.HittableEnemies,
            DynamicVars.Power<StrengthPower>().BaseValue,
            Owner.Creature,
            this
        );
    }

    protected override void OnUpgrade()
    {
        DynamicVars.Energy.UpgradeValueBy(1);
        DynamicVars.Cards.UpgradeValueBy(1);
    }
}
