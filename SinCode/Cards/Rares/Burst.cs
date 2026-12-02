using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using Sin.SinCode.Api.Cards;

namespace Sin.SinCode.Cards.Rares;

public class Burst() : SinCard(1, CardType.Skill, CardRarity.Rare, TargetType.Self)
{
    private const string CostIncrease = "CostIncrease";

    protected override IEnumerable<DynamicVar> CanonicalVars =>
        [new EnergyVar(5), new(CostIncrease, 2)];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await PlayerCmd.GainEnergy(DynamicVars.Energy.BaseValue, Owner);
        EnergyCost.SetThisTurn(EnergyCost.GetResolved() + DynamicVars[CostIncrease].IntValue);
    }

    protected override void OnUpgrade()
    {
        DynamicVars[CostIncrease].UpgradeValueBy(-1);
    }
}
