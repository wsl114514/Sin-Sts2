using BaseLib.Utils;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Models;
using Sin.SinCode.Api.Interfaces;

namespace Sin.SinCode.Api;

public static class SinHook
{
    public static async Task AfterTransform(
        ICombatState combatState,
        CardModel original,
        CardModel transformed
    )
    {
        await HookUtils.Dispatch<IAfterTransform>(
            combatState,
            m => m.AfterTransform(original, transformed)
        );
    }
}
