using MegaCrit.Sts2.Core.CardSelection;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using Sin.SinCode.Api.Relics;

namespace Sin.SinCode.Relics;

public class Matchbox : SinRelic
{
    public override RelicRarity Rarity => RelicRarity.Rare;

    protected override IEnumerable<DynamicVar> CanonicalVars => [new GoldVar(10)];

    public override async Task AfterPlayerTurnStart(
        PlayerChoiceContext choiceContext,
        Player player
    )
    {
        if (Status != RelicStatus.Active || player != Owner)
        {
            return;
        }

        var pref = new CardSelectorPrefs(SelectionScreenPrompt, 1);
        var cards = await CardSelectCmd.FromHand(choiceContext, Owner, pref, null, this);
        var card = cards.FirstOrDefault();
        if (card != null)
        {
            await CardCmd.Exhaust(choiceContext, card);
            await PlayerCmd.GainGold(DynamicVars.Gold.BaseValue, Owner);
        }
        Status = RelicStatus.Normal;
    }

    public override Task BeforeCombatStart()
    {
        Status = RelicStatus.Active;
        return Task.CompletedTask;
    }
}
