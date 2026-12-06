using BaseLib.Abstracts;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;
using Sin.SinCode.Api;
using Sin.SinCode.Api.Cards;
using Sin.SinCode.Api.Powers;

namespace Sin.SinCode.Cards.Uncommons;

public class Adapt() : SinCard(1, CardType.Skill, CardRarity.Uncommon, TargetType.Self)
{
    protected override IEnumerable<DynamicVar> CanonicalVars =>
        [new PowerVar<DrawCardsNextTurnPower>(3)];
    public override IEnumerable<CardKeyword> CanonicalKeywords => [CardKeyword.Exhaust];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        var power = Owner
            .CombatPowerGeneration()
            .NextItem(
                ModelDb
                    .AllPowers.Where(p =>
                        p is SinPower and not IHasSecondAmount && p.Type == PowerType.Buff
                    )
                    .ToList()
            );
        if (power != null)
            await PowerCmd.Apply(
                choiceContext,
                power.ToMutable(),
                Owner.Creature,
                1,
                Owner.Creature,
                this
            );
        await CommonActions.Apply<DrawCardsNextTurnPower>(choiceContext, this, cardPlay);
    }

    protected override void OnUpgrade()
    {
        EnergyCost.UpgradeBy(-1);
    }
}
