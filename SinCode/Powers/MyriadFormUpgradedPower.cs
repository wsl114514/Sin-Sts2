using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using Sin.SinCode.Api;
using Sin.SinCode.Api.Powers;
using STS2RitsuLib.Cards.FreePlay;

namespace Sin.SinCode.Powers;

public class MyriadFormUpgradedPower : SinPower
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
            .AllCharacterCardPools.Where(c => c.GetType() != player.Character.CardPool.GetType())
            .SelectMany(p =>
                p.GetUnlockedCards(player.UnlockState, player.RunState.CardMultiplayerConstraint)
            )
            .ToList();

        var cards = allCards
            .TakeRandomUpTo(player.RunState.Rng.CombatCardGeneration, Amount)
            .Select(c => c.ToMutable())
            .ToList();

        foreach (var card in cards)
        {
            CombatState.AddCard(card, player);
            card.SetToFreeForRestOfTurn();
            card.EnergyCost.SetUntilPlayed(0);
            FreePlayBindingRegistry.MarkCardFreeNextPlay(card);
        }

        await CardPileCmd.Add(cards, PileType.Hand);
    }
}
