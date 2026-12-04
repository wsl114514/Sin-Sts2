using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using Sin.SinCode.Api.Cards;
using Sin.SinCode.Powers;

namespace Sin.SinCode.Cards.Rares;

public class Deceit() : SinCard(1, CardType.Power, CardRarity.Rare, TargetType.Self)
{
    private const string TheftThreshold = "TheftThreshold";
    protected override IEnumerable<DynamicVar> CanonicalVars => [new(TheftThreshold, 15)];
    protected override IEnumerable<IHoverTip> AdditionalHoverTips =>
        [HoverTipFactory.FromPower<Theft>()];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        var theft = Owner.Creature.GetPowerAmount<Theft>();
        await PowerCmd.Remove<Theft>(Owner.Creature);
        if (theft != DynamicVars[TheftThreshold].BaseValue)
        {
            return;
        }

        var mobs = CombatState!.HittableEnemies;
        foreach (var mob in mobs)
        {
            await CreatureCmd.Stun(mob);
        }
    }

    protected override void OnUpgrade()
    {
        AddKeyword(CardKeyword.Retain);
    }
}
