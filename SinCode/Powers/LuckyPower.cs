using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using Sin.SinCode.Api.Powers;

namespace Sin.SinCode.Powers;

public class LuckyPower : SinPower
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;
    public override int DisplayAmount => 2;
    public override PowerInstanceType InstanceType => PowerInstanceType.Instanced;

    public override decimal ModifyGoldGained(Player player, decimal amount)
    {
        if (player.Creature != Owner)
        {
            return amount;
        }

        return 2 * amount;
    }

    public override async Task AfterSideTurnEnd(
        PlayerChoiceContext choiceContext,
        CombatSide side,
        IEnumerable<Creature> participants
    )
    {
        if (side != CombatSide.Player)
        {
            return;
        }

        await PowerCmd.Decrement(this);
    }
}
