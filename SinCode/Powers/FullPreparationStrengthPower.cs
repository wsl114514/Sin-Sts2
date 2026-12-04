using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;

namespace Sin.SinCode.Powers;

public class FullPreparationStrengthPower : TemporaryStrengthPower
{
    public override AbstractModel OriginModel => ModelDb.Power<FullPreparationPower>();
}
