using BaseLib.Utils;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.ValueProps;
using Sin.SinCode.Api;
using Sin.SinCode.Api.Cards;
using Sin.SinCode.Cards.Ancients;
using STS2RitsuLib.Interop.AutoRegistration;

namespace Sin.SinCode.Cards.Basics;

[RegisterCharacterStarterCard(typeof(Characters.Sin), Order = 2)]
[RegisterArchaicToothTranscendence(typeof(ThousandFaces))]
public class Imitate() : SinCard(0, CardType.Attack, CardRarity.Basic, TargetType.AnyEnemy)
{
    protected override IEnumerable<DynamicVar> CanonicalVars => [new DamageVar(6, ValueProp.Move)];
    public override IEnumerable<CardKeyword> CanonicalKeywords => [SinKeywords.Transform];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        var target = cardPlay.Target;
        if (target == null)
        {
            return;
        }

        var hasStrength = target.HasPower<StrengthPower>();
        var hasDexterity = target.HasPower<DexterityPower>();
        if (hasStrength && !hasDexterity)
        {
            await CommonActions.ApplySelf<StrengthPower>(
                choiceContext,
                this,
                target.GetPowerAmount<StrengthPower>()
            );
        }
        else if (!hasStrength && hasDexterity)
        {
            await CommonActions.ApplySelf<DexterityPower>(
                choiceContext,
                this,
                target.GetPowerAmount<DexterityPower>()
            );
        }
        else if (hasStrength && hasDexterity)
        {
            var random = Owner.CombatGambling().NextBool();
            if (random)
            {
                await CommonActions.ApplySelf<StrengthPower>(
                    choiceContext,
                    this,
                    target.GetPowerAmount<StrengthPower>()
                );
            }
            else
            {
                await CommonActions.ApplySelf<DexterityPower>(
                    choiceContext,
                    this,
                    target.GetPowerAmount<DexterityPower>()
                );
            }
        }

        await CommonActions.CardAttack(this, cardPlay).Execute(choiceContext);
    }

    protected override void OnUpgrade()
    {
        AddKeyword(CardKeyword.Retain);
        DynamicVars.Damage.UpgradeValueBy(3);
    }
}
