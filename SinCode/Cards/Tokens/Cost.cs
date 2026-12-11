using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.CardPools;
using Sin.SinCode.Api.Cards;
using Sin.SinCode.Api.Interfaces;
using STS2RitsuLib.Interop.AutoRegistration;

namespace Sin.SinCode.Cards.Tokens;

[RegisterCard(typeof(TokenCardPool))]
public class Cost()
    : SinBaseCard(-1, CardType.Status, CardRarity.Status, TargetType.Self),
        IAfterTransform
{
    protected override IEnumerable<DynamicVar> CanonicalVars => [new GoldVar(4)];

    public override IEnumerable<CardKeyword> CanonicalKeywords =>
        [CardKeyword.Unplayable, CardKeyword.Retain];

    public async Task AfterTransform(CardModel original, CardModel transformed)
    {
        if (original != this)
        {
            return;
        }

        await PlayerCmd.GainGold(DynamicVars.Gold.BaseValue, Owner);
    }
}
