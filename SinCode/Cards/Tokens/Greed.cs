using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Models.CardPools;
using Sin.SinCode.Api.Cards;
using STS2RitsuLib.Interop.AutoRegistration;

namespace Sin.SinCode.Cards.Tokens;

[RegisterCard(typeof(TokenCardPool))]
public class Greed() : SinBaseCard(-1, CardType.Curse, CardRarity.Status, TargetType.Self)
{
    public override IEnumerable<CardKeyword> CanonicalKeywords =>
        [CardKeyword.Retain, CardKeyword.Unplayable];
}
