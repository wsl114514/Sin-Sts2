using BaseLib.Abstracts;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using Sin.SinCode.Api.Powers;

namespace Sin.SinCode.Powers;

public class LightLoadPower : SinPower, IHasSecondAmount
{
    private const string BlockLoss = "BlockLoss";
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;

    public int Lose
    {
        get => DynamicVars[BlockLoss].IntValue;
        set
        {
            DynamicVars[BlockLoss].BaseValue = value;
            InvokeDisplayAmountChanged();
        }
    }

    protected override IEnumerable<DynamicVar> CanonicalVars => [new(BlockLoss, 0)];

    public override decimal ModifyMaxEnergy(Player player, decimal amount)
    {
        if (player.Creature != Owner)
        {
            return base.ModifyMaxEnergy(player, amount);
        }
        return base.ModifyMaxEnergy(player, amount) + Amount;
    }

    public override async Task BeforeSideTurnEndVeryEarly(
        PlayerChoiceContext choiceContext,
        CombatSide side,
        IEnumerable<Creature> participants
    )
    {
        if (side != CombatSide.Player)
        {
            return;
        }
        await CreatureCmd.LoseBlock(choiceContext, Owner, Lose, Owner);
    }

    public string GetSecondAmount() => $"{BlockLoss}";
}
