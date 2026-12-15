using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;
using Sin.SinCode.Api.Cards;
using Sin.SinCode.Powers;

namespace Sin.SinCode.Cards.Rares;

public class CoinBurst() : SinCard(1, CardType.Attack, CardRarity.Rare, TargetType.AnyEnemy)
{
    private const string TheftMultiplier = "TheftMultiplier";

    protected override IEnumerable<DynamicVar> CanonicalVars =>
        [new DamageVar(3, ValueProp.Move), new(TheftMultiplier, 2)];
    protected override IEnumerable<IHoverTip> AdditionalHoverTips =>
        [HoverTipFactory.FromPower<Theft>()];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        var d = await CommonActions.CardAttack(this, cardPlay).Execute(choiceContext);
        var amount =
            d.Results.SelectMany(l => l.Select(r => r.TotalDamage)).Sum()
            * DynamicVars[TheftMultiplier].BaseValue;
        await PowerCmd.Apply<Theft>(choiceContext, Owner.Creature, amount, Owner.Creature, this);
    }

    protected override void OnUpgrade()
    {
        EnergyCost.UpgradeBy(-1);
    }
}
