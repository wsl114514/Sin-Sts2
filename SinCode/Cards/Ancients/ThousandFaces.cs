using BaseLib.Abstracts;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.ValueProps;
using Sin.SinCode.Api;
using Sin.SinCode.Api.Cards;
using Sin.SinCode.Api.Powers;

namespace Sin.SinCode.Cards.Ancients;

public class ThousandFaces() : SinCard(0, CardType.Skill, CardRarity.Ancient, TargetType.AllEnemies)
{
    public override IEnumerable<CardKeyword> CanonicalKeywords =>
        [SinKeywords.TransformAncient, CardKeyword.Eternal];

    protected override IEnumerable<DynamicVar> CanonicalVars => [new DamageVar(14, ValueProp.Move)];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await CommonActions.CardAttack(this, cardPlay).Execute(choiceContext);
        await TryCopy<StrengthPower>(choiceContext);
        await TryCopy<DexterityPower>(choiceContext);
        var power = Owner
            .CombatPowerGeneration()
            .NextItem(
                ModelDb
                    .AllPowers.Where(p =>
                        p is SinPower and not IHasSecondAmount && p.Type == PowerType.Buff
                    )
                    .ToList()
            );
        if (power != null)
            await PowerCmd.Apply(
                choiceContext,
                power.ToMutable(),
                Owner.Creature,
                1,
                Owner.Creature,
                this
            );
    }

    private async Task TryCopy<T>(PlayerChoiceContext choiceContext)
        where T : PowerModel
    {
        var amount = CombatState!.HittableEnemies.Select(e => e.GetPowerAmount<T>()).Sum();
        await PowerCmd.Apply<T>(choiceContext, Owner.Creature, amount, Owner.Creature, this);
    }

    protected override void OnUpgrade()
    {
        DynamicVars.Damage.UpgradeValueBy(4);
    }
}
