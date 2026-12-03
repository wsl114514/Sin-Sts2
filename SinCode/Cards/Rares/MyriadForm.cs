using BaseLib.Extensions;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using Sin.SinCode.Api.Cards;
using Sin.SinCode.Powers;

namespace Sin.SinCode.Cards.Rares;

public class MyriadForm() : SinCard(3, CardType.Power, CardRarity.Rare, TargetType.Self)
{
    protected override IEnumerable<DynamicVar> CanonicalVars => [new PowerVar<MyriadFormPower>(2)];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        if (IsUpgraded)
        {
            await PowerCmd.Apply<MyriadFormUpgradedPower>(
                choiceContext,
                Owner.Creature,
                DynamicVars.Power<MyriadFormPower>().BaseValue,
                Owner.Creature,
                this
            );
        }
        else
        {
            await CommonActions.Apply<MyriadFormPower>(choiceContext, this, cardPlay);
        }
    }
}
