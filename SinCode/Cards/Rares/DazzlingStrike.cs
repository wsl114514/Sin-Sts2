using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.ValueProps;
using Sin.SinCode.Api.Cards;
using Sin.SinCode.Powers;

namespace Sin.SinCode.Cards.Rares;

public class DazzlingStrike() : SinCard(2, CardType.Attack, CardRarity.Rare, TargetType.AnyEnemy)
{
    private const string TheftThreshold = "TheftThreshold";

    protected override IEnumerable<DynamicVar> CanonicalVars =>
        [
            new DamageVar(10, ValueProp.Move),
            new IntVar(TheftThreshold, 15),
            new PowerVar<IntangiblePower>(1),
        ];
    protected override HashSet<CardTag> CanonicalTags => [CardTag.Strike];
    protected override IEnumerable<IHoverTip> AdditionalHoverTips =>
        [HoverTipFactory.FromPower<Theft>()];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await CommonActions.CardAttack(this, cardPlay).Execute(choiceContext);
        var a = Owner.Creature.GetPowerAmount<Theft>();
        await PowerCmd.Remove<Theft>(Owner.Creature);
        if (a == DynamicVars[TheftThreshold].BaseValue)
        {
            await CommonActions.Apply<IntangiblePower>(choiceContext, this, cardPlay);
        }
    }

    protected override void OnUpgrade()
    {
        DynamicVars.Damage.UpgradeValueBy(6);
        DynamicVars[TheftThreshold].UpgradeValueBy(-3);
    }
}
