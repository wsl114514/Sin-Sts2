using MegaCrit.Sts2.Core.CardSelection;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using Sin.SinCode.Api.Relics;

namespace Sin.SinCode.Relics;

public class CardBelt : SinRelic
{
    public override RelicRarity Rarity => RelicRarity.Rare;

    protected override IEnumerable<DynamicVar> CanonicalVars => [new CardsVar(3)];

    public override async Task AfterPlayerTurnStart(
        PlayerChoiceContext choiceContext,
        Player player
    )
    {
        if (Status != RelicStatus.Active || player != Owner)
        {
            return;
        }

        var pref = new CardSelectorPrefs(SelectionScreenPrompt, DynamicVars.Cards.IntValue);
        var cards = await CardSelectCmd.FromHand(choiceContext, Owner, pref, null, this);
        foreach (var card in cards)
        {
            card.AddKeyword(CardKeyword.Retain);
        }
        Status = RelicStatus.Normal;
    }

    public override Task BeforeCombatStart()
    {
        Status = RelicStatus.Active;
        return Task.CompletedTask;
    }
}
