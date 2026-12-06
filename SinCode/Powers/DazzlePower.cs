using BaseLib.Abstracts;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Commands.Builders;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using Sin.SinCode.Api;
using Sin.SinCode.Api.Powers;

namespace Sin.SinCode.Powers;

public class DazzlePower : SinPower
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;

    public override async Task AfterAttack(PlayerChoiceContext choiceContext, AttackCommand command)
    {
        var source = command.ModelSource;
        if (source is not CardModel cardSource || cardSource.Owner.Creature != Owner)
        {
            return;
        }
        var rng = cardSource.Owner.CombatPowerGeneration();
        var allPowers = ModelDb
            .AllPowers.Where(p =>
                p is SinPower and not IHasSecondAmount && p.Type == PowerType.Buff
            )
            .ToList();
        var addPowers = allPowers.TakeRandomUpTo(rng, Amount);
        foreach (var power in addPowers)
        {
            await PowerCmd.Apply(choiceContext, power.ToMutable(), Owner, 1, Owner, null);
        }
    }
}
