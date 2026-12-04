using BaseLib.Extensions;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using Sin.SinCode.Api.Cards;
using Sin.SinCode.Powers;

namespace Sin.SinCode.Cards.Rares;

public class BottomDraw() : SinCard(1, CardType.Power, CardRarity.Rare, TargetType.Self)
{
    protected override IEnumerable<DynamicVar> CanonicalVars => [new PowerVar<BottomDrawPower>(3)];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        if (IsUpgraded)
        {
            await PowerCmd.Apply<BottomDrawUpgradedPower>(
                choiceContext,
                Owner.Creature,
                DynamicVars.Power<BottomDrawPower>().BaseValue,
                Owner.Creature,
                this
            );
        }
        else
        {
            await CommonActions.Apply<BottomDrawPower>(choiceContext, this, cardPlay);
        }
    }
}
