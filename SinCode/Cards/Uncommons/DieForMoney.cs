using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using Sin.SinCode.Api.Cards;

namespace Sin.SinCode.Cards.Uncommons;

public class DieForMoney() : SinCard(1, CardType.Skill, CardRarity.Uncommon, TargetType.Self)
{
    private const string GoldMultiplier = "GoldMultiplier";
    protected override IEnumerable<DynamicVar> CanonicalVars => [new(GoldMultiplier, 1)];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        var block = Owner.Creature.Block;
        await CreatureCmd.LoseBlock(choiceContext, Owner.Creature, block, Owner.Creature);
        await PlayerCmd.GainGold(DynamicVars[GoldMultiplier].BaseValue * block, Owner);
    }

    protected override void OnUpgrade()
    {
        DynamicVars[GoldMultiplier].UpgradeValueBy(1);
    }
}
