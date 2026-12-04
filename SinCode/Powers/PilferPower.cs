using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.Rewards;
using MegaCrit.Sts2.Core.Rooms;
using MegaCrit.Sts2.Core.Runs;
using Sin.SinCode.Api.Powers;

namespace Sin.SinCode.Powers;

public class PilferPower : SinPower
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;

    public override Task AfterCombatEnd(CombatRoom room)
    {
        var player = Owner.Player;
        if (player == null)
        {
            return Task.CompletedTask;
        }
        for (var i = 0; i < Amount; i++)
        {
            room.AddExtraReward(
                player,
                new CardReward(CardCreationOptions.ForRoom(player, room.RoomType), 3, player)
            );
        }
        return Task.CompletedTask;
    }
}
