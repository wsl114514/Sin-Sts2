using BaseLib.Extensions;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using Sin.SinCode.Api.Cards;
using Sin.SinCode.Powers;

namespace Sin.SinCode.Cards.Uncommons;

public class LightLoad() : SinCard(1, CardType.Power, CardRarity.Uncommon, TargetType.Self)
{
    private const string BlockLoss = "BlockLoss";

    protected override IEnumerable<DynamicVar> CanonicalVars =>
        [new PowerVar<LightLoadPower>(1), new(BlockLoss, 8)];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        (await CommonActions.Apply<LightLoadPower>(choiceContext, this, cardPlay))[0].Lose +=
            DynamicVars[BlockLoss].IntValue;
    }

    protected override void OnUpgrade()
    {
        DynamicVars.Power<LightLoadPower>().UpgradeValueBy(1);
    }
}
