using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;
using Sin.SinCode.Api.Powers;
using Sin.SinCode.Cards.Rares;

namespace Sin.SinCode.Powers;

public class ComboKnifePower : SinPower
{
    public override PowerType Type => PowerType.Debuff;
    public override PowerStackType StackType => PowerStackType.Counter;
    public override PowerInstanceType InstanceType => PowerInstanceType.Instanced;

    protected override object? InitInternalData() => new Data();

    public override int DisplayAmount => (int)(HpQuota - GetInternalData<Data>().DamageReceived);

    private decimal HpQuota => (decimal)Owner.MaxHp / 10;

    public override async Task AfterDamageReceived(
        PlayerChoiceContext choiceContext,
        Creature target,
        DamageResult result,
        ValueProp props,
        Creature? dealer,
        CardModel? cardSource
    )
    {
        if (target != Owner || result.WasFullyBlocked)
            return;
        var internalData = GetInternalData<Data>();
        internalData.DamageReceived += result.UnblockedDamage;
        InvokeDisplayAmountChanged();
        while (internalData.DamageReceived >= HpQuota)
        {
            internalData.DamageReceived -= HpQuota;
            InvokeDisplayAmountChanged();
            var players = CombatState.Players.Where(p => p.Creature.IsAlive).ToList();
            foreach (
                var card in players.Select(player => CombatState.CreateCard<ComboKnife>(player))
            )
            {
                await CardPileCmd.Add(card, PileType.Discard);
            }
        }
    }

    private class Data
    {
        public decimal DamageReceived;
    }
}
