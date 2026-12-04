using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using Sin.SinCode.Api.Powers;

namespace Sin.SinCode.Powers;

public class Theft : SinPower
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;

    public override async Task AfterPlayerTurnStart(
        PlayerChoiceContext choiceContext,
        Player player
    )
    {
        if (Owner != player.Creature)
        {
            return;
        }

        var amount = Amount;
        var cashOut = Owner.GetPower<CashOutPower>();
        if (cashOut != null)
        {
            amount *= cashOut.Amount + 1;
        }

        await PlayerCmd.GainGold(amount, player);
        await PowerCmd.Remove(this);
    }
}
