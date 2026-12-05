using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;
using Sin.SinCode.Api;
using Sin.SinCode.Api.Cards;
using STS2RitsuLib.Combat.SecondaryResources;

namespace Sin.SinCode.Cards.Commons;

public class CoinFlip()
    : SinCard(0, CardType.Attack, CardRarity.Common, TargetType.AnyEnemy),
        ISecondaryResourceHookListener
{
    protected override IEnumerable<DynamicVar> CanonicalVars => [new DamageVar(4, ValueProp.Move)];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await CommonActions.CardAttack(this, cardPlay).Execute(choiceContext);
    }

    public async Task AfterSecondaryResourceChanged(SecondaryResourceChangeContext context)
    {
        if (
            !IsMutable
            || context.Definition != Gold.Definition
            || context.Delta <= 0
            || context.Player != Owner
        )
        {
            return;
        }
        if (Pile == null || Pile.Type == PileType.Hand || Pile.Type == PileType.Deck)
        {
            return;
        }
        await CardPileCmd.Add(this, PileType.Hand);
    }

    protected override void OnUpgrade()
    {
        DynamicVars.Damage.UpgradeValueBy(2);
    }
}
