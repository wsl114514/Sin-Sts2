using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;
using Sin.SinCode.Api;
using Sin.SinCode.Api.Cards;

namespace Sin.SinCode.Cards.Ancients;

public class ThousandFaces() : SinCard(1, CardType.Skill, CardRarity.Ancient, TargetType.AnyEnemy)
{
    public override IEnumerable<CardKeyword> CanonicalKeywords =>
        [SinKeywords.TransformAncient, CardKeyword.Eternal];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        var target = cardPlay.Target;
        if (target == null)
        {
            return;
        }
        await TryCopy<StrengthPower>(choiceContext, target);
        await TryCopy<DexterityPower>(choiceContext, target);
        await TryCopy<PlatingPower>(choiceContext, target);
        await TryCopy<SlipperyPower>(choiceContext, target);
        await TryCopy<ArtifactPower>(choiceContext, target);
        await TryCopy<IntangiblePower>(choiceContext, target);
    }

    private async Task TryCopy<T>(PlayerChoiceContext choiceContext, Creature target)
        where T : PowerModel
    {
        var power = target.GetPower<T>();
        if (power == null)
        {
            return;
        }

        await PowerCmd.Apply<T>(
            choiceContext,
            Owner.Creature,
            target.GetPowerAmount<T>(),
            Owner.Creature,
            this
        );
    }

    protected override void OnUpgrade()
    {
        EnergyCost.UpgradeBy(-1);
    }
}
