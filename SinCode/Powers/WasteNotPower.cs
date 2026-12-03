using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using Sin.SinCode.Api;
using Sin.SinCode.Api.Powers;

namespace Sin.SinCode.Powers;

public class WasteNotPower : SinPower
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

        var allCards = PileType
            .Exhaust.GetPile(player)
            .Cards.Where(c =>
                c.Keywords.Contains(CardKeyword.Exhaust)
                || c.Keywords.Contains(CardKeyword.Ethereal)
            )
            .ToList();
        var cards = allCards.TakeRandomUpTo(player.RunState.Rng.CombatCardSelection, Amount);
        await CardPileCmd.Add(cards, PileType.Hand);
    }
}
