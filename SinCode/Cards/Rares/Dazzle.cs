using BaseLib.Abstracts;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using Sin.SinCode.Api;
using Sin.SinCode.Api.Cards;
using Sin.SinCode.Api.Powers;

namespace Sin.SinCode.Cards.Rares;

public class Dazzle() : SinCard(1, CardType.Power, CardRarity.Rare, TargetType.Self)
{
    private const string PowerCount = "PowerCount";

    protected override IEnumerable<DynamicVar> CanonicalVars => [new(PowerCount, 3)];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        var rng = Owner.CombatPowerGeneration();
        var allPowers = ModelDb
            .AllPowers.Where(p =>
                p is SinPower and not IHasSecondAmount && p.Type == PowerType.Buff
            )
            .ToList();
        var addPowers = allPowers.TakeRandomUpTo(rng, DynamicVars[PowerCount].IntValue);
        foreach (var power in addPowers)
        {
            await PowerCmd.Apply(
                choiceContext,
                power.ToMutable(),
                Owner.Creature,
                1,
                Owner.Creature,
                this
            );
        }
    }

    protected override void OnUpgrade()
    {
        DynamicVars[PowerCount].UpgradeValueBy(1);
    }
}
