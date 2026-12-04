using BaseLib.Utils;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;
using Sin.SinCode.Api.Cards;
using Sin.SinCode.Api.Interfaces;

namespace Sin.SinCode.Cards.Rares;

public class VanishingTrick()
    : SinCard(6, CardType.Attack, CardRarity.Rare, TargetType.AnyEnemy),
        IAfterTransform
{
    protected override IEnumerable<DynamicVar> CanonicalVars => [new DamageVar(60, ValueProp.Move)];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await CommonActions.CardAttack(this, cardPlay).Execute(choiceContext);
        EnergyCost.AddThisCombat(-1);
    }

    protected override void OnUpgrade()
    {
        DynamicVars.Damage.UpgradeValueBy(15);
    }

    public Task AfterTransform(CardModel original, CardModel transformed)
    {
        EnergyCost.AddThisTurn(-1);
        return Task.CompletedTask;
    }

    public override Task AfterCardExhausted(
        PlayerChoiceContext choiceContext,
        CardModel card,
        bool causedByEthereal
    )
    {
        EnergyCost.AddThisTurn(-1);
        return Task.CompletedTask;
    }
}
