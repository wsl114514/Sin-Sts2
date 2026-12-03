using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Models.CardPools;
using Sin.SinCode.Api.Cards;
using STS2RitsuLib.Interop.AutoRegistration;

namespace Sin.SinCode.Cards.Tokens;

[RegisterCard(typeof(TokenCardPool))]
public class Cost() : SinBaseCard(-1, CardType.Status, CardRarity.Status, TargetType.Self)
{
    public override IEnumerable<CardKeyword> CanonicalKeywords => [CardKeyword.Unplayable];
}
