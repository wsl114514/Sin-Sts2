using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;
using Sin.SinCode.Cards.Commons;

namespace Sin.SinCode.Powers;

public class FullPreparationStrengthPower : TemporaryStrengthPower
{
    public override AbstractModel OriginModel => ModelDb.Card<FullPreparation>();
}
