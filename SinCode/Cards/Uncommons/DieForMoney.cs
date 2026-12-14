using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using Sin.SinCode.Api.Cards;

namespace Sin.SinCode.Cards.Uncommons;

public class DieForMoney() : SinCard(1, CardType.Skill, CardRarity.Uncommon, TargetType.Self)
{
    private const string GoldMultiplier = "GoldMultiplier";
    protected override IEnumerable<DynamicVar> CanonicalVars => [new(GoldMultiplier, 2)];
    public override IEnumerable<CardKeyword> CanonicalKeywords => [CardKeyword.Retain];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        var block = Owner.Creature.Block;
        if (block <= 0)
        {
            return;
        }

        await CreatureCmd.LoseBlock(choiceContext, Owner.Creature, block, null);
        var removedBlock = block - Owner.Creature.Block;
        if (removedBlock > 0)
        {
            await PlayerCmd.GainGold(DynamicVars[GoldMultiplier].BaseValue * removedBlock, Owner);
        }
    }

    protected override void OnUpgrade()
    {
        DynamicVars[GoldMultiplier].UpgradeValueBy(1);
    }
}
