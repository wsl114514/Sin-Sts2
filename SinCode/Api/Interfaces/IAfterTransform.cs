using MegaCrit.Sts2.Core.Models;

namespace Sin.SinCode.Api.Interfaces;

public interface IAfterTransform
{
    Task AfterTransform(CardModel original, CardModel transformed);
}
