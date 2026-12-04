using MegaCrit.Sts2.Core.Entities.Powers;
using Sin.SinCode.Api.Powers;

namespace Sin.SinCode.Powers;

public class CashOutPower : SinPower
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;
}
