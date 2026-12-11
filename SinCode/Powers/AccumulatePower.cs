using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.ValueProps;
using Sin.SinCode.Api;
using Sin.SinCode.Api.Powers;
using STS2RitsuLib.Combat.SecondaryResources;

namespace Sin.SinCode.Powers;

public class AccumulatePower : SinPower, ISecondaryResourceHookListener
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Single;

    public override async Task AfterModifyingGoldGained(Player player, decimal amount)
    {
        if (Owner != player.Creature)
        {
            return;
        }
        await CreatureCmd.GainBlock(Owner, amount, ValueProp.Move, null);
    }

    public async Task AfterSecondaryResourceChanged(SecondaryResourceChangeContext context)
    {
        if (
            context.Definition != Gold.Definition
            || context.Delta <= 0
            || context.Player.Creature != Owner
        )
        {
            return;
        }
        await CreatureCmd.GainBlock(Owner, context.Delta, ValueProp.Move, null);
    }
}
