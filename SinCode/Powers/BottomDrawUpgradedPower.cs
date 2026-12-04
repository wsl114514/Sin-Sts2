using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using Sin.SinCode.Api;
using Sin.SinCode.Api.Powers;
using Sin.SinCode.Characters;

namespace Sin.SinCode.Powers;

public class BottomDrawUpgradedPower : SinPower
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;

    public override async Task AfterPlayerTurnStart(
        PlayerChoiceContext choiceContext,
        Player player
    )
    {
        if (player.Creature != Owner)
        {
            return;
        }

        var allCards = ModelDb
            .AllCharacterCardPools.Where(c => c is not SinCardPool)
            .SelectMany(p =>
                p.GetUnlockedCards(player.UnlockState, player.RunState.CardMultiplayerConstraint)
            )
            .Where(c => c.GainsBlock)
            .ToList();

        var cards = allCards
            .TakeRandomUpTo(player.RunState.Rng.CombatCardGeneration, Amount)
            .Select(c => c.ToMutable())
            .ToList();

        foreach (var card in cards)
        {
            CombatState.AddCard(card, player);
            card.AddKeyword(CardKeyword.Ethereal);
            CardCmd.Upgrade(card);
        }

        await CardPileCmd.Add(cards, PileType.Hand);
    }
}
