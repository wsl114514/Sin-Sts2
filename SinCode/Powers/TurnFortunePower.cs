using MegaCrit.Sts2.Core.CardSelection;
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

public class TurnFortunePower : SinPower
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;

    public override decimal ModifyHandDraw(Player player, decimal count)
    {
        if (player.Creature != Owner)
        {
            return count;
        }

        return count + Amount;
    }

    public override async Task AfterPlayerTurnStart(
        PlayerChoiceContext choiceContext,
        Player player
    )
    {
        if (player.Creature != Owner)
        {
            return;
        }

        var pref = new CardSelectorPrefs(CardSelectorPrefs.TransformSelectionPrompt, 1);
        var card = (
            await CardSelectCmd.FromHand(choiceContext, player, pref, null, this)
        ).FirstOrDefault();
        if (card == null)
        {
            return;
        }
        var target = SinUtils.GetTransformResult(
            card,
            player.RunState.Rng.CombatCardGeneration,
            ModelDb.CardPool<SinCardPool>(),
            c => c.Rarity == CardRarity.Rare
        );
        await CardCmd.Transform(card, target);
    }
}
