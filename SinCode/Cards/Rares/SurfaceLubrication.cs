using BaseLib.Utils;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;
using Sin.SinCode.Api.Cards;
using Sin.SinCode.Api.Interfaces;

namespace Sin.SinCode.Cards.Rares;

public class SurfaceLubrication()
    : SinCard(1, CardType.Skill, CardRarity.Rare, TargetType.Self),
        IAfterTransform
{
    protected override IEnumerable<DynamicVar> CanonicalVars => [new BlockVar(11, ValueProp.Move)];
    public override bool GainsBlock => true;

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await CommonActions.CardBlock(this, cardPlay);
    }

    public async Task AfterTransform(CardModel original, CardModel transformed)
    {
        if (transformed == this || transformed.Owner != Owner)
        {
            return;
        }
        await TryMoveFromDrawToHand();
    }

    public override async Task AfterCardGeneratedForCombat(CardModel card, Player? creator)
    {
        if (card == this || creator != Owner)
        {
            return;
        }
        await TryMoveFromDrawToHand();
    }

    private async Task TryMoveFromDrawToHand()
    {
        if (
            !IsMutable
            || CombatManager.Instance.IsOverOrEnding
            || Owner.Creature.IsDead
            || Pile?.Type != PileType.Draw
        )
        {
            return;
        }
        if (PileType.Hand.GetPile(Owner).Cards.Count >= CardPile.MaxCardsInHand)
        {
            return;
        }
        await CardPileCmd.Add(this, PileType.Hand);
    }

    protected override void OnUpgrade()
    {
        DynamicVars.Block.UpgradeValueBy(4);
    }
}
