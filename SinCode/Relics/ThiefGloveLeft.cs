using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Merchant;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.Helpers;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.RelicPools;
using MegaCrit.Sts2.Core.Nodes;
using MegaCrit.Sts2.Core.Nodes.GodotExtensions;
using MegaCrit.Sts2.Core.Rooms;
using MegaCrit.Sts2.Core.Runs;
using MegaCrit.Sts2.Core.TestSupport;
using Sin.SinCode.Api;
using Sin.SinCode.Api.Relics;

namespace Sin.SinCode.Relics;

public class ThiefGloveLeft : SinRelic
{
    private const string Increase = "Increase";
    public override RelicRarity Rarity => RelicRarity.Uncommon;
    protected override IEnumerable<DynamicVar> CanonicalVars => [new(Increase, 50)];

    protected override bool IsAllowedInternal(IRunState runState)
    {
        if (IsLateInAct3(runState))
        {
            return runState.GameMode != GameMode.Blitz;
        }
        return true;
    }

    public override Task AfterRoomEntered(AbstractRoom room)
    {
        if (room.RoomType != RoomType.Shop || Owner.Creature.IsDead)
        {
            return Task.CompletedTask;
        }

        var relic = PickShopRelic();
        if (relic == null)
        {
            return Task.CompletedTask;
        }

        // Defer obtainment until room entry and fade-in complete so interactive shop relics
        // (e.g. Dolly's Mirror, Orrery, Cauldron) open their UI over the visible shop room.
        TaskHelper.RunSafely(ObtainRelicAfterTransition(room, relic.ToMutable()));
        return Task.CompletedTask;
    }

    private RelicModel? PickShopRelic()
    {
        bool IsUnownedShopRelic(RelicModel candidate) =>
            candidate.Rarity == RelicRarity.Shop
            && candidate.IsAllowed(Owner.RunState)
            && Owner.Relics.All(owned => owned.Id != candidate.Id);

        if (Owner.RelicGrabBag.IsPopulated)
        {
            var pulled = Owner.RelicGrabBag.PullFromFront(
                RelicRarity.Shop,
                IsUnownedShopRelic,
                Owner.RunState
            );
            if (pulled != null)
            {
                Owner.RunState.SharedRelicGrabBag.Remove(pulled);
                return pulled;
            }
        }

        var poolRelics = ModelDb
            .RelicPool<SharedRelicPool>()
            .GetUnlockedRelics(Owner.UnlockState)
            .Concat(Owner.Character.RelicPool.GetUnlockedRelics(Owner.UnlockState))
            .Where(IsUnownedShopRelic);
        return Owner.RelicGeneration().NextItem(poolRelics);
    }

    private async Task ObtainRelicAfterTransition(AbstractRoom room, RelicModel relic)
    {
        if (TestMode.IsOff && NRun.Instance != null)
        {
            const int maxWaitFrames = 240;
            for (var frame = 0; frame < maxWaitFrames; frame++)
            {
                if (!RunManager.Instance.IsInProgress || NRun.Instance == null)
                {
                    return;
                }

                if (
                    !RunManager.Instance.IsChangingRooms
                    && !(NGame.Instance?.Transition.InTransition ?? false)
                )
                {
                    break;
                }

                await NRun.Instance.AwaitProcessFrame();
            }
        }

        if (
            !RunManager.Instance.IsInProgress
            || Owner.Creature.IsDead
            || Owner.RunState.CurrentRoom != room
        )
        {
            return;
        }

        Flash();
        await RelicCmd.Obtain(relic, Owner);
    }

    public override decimal ModifyMerchantPrice(
        Player player,
        MerchantEntry entry,
        decimal originalPrice
    )
    {
        if (player != Owner || entry is not MerchantRelicEntry)
        {
            return originalPrice;
        }
        return originalPrice * (1 + DynamicVars[Increase].BaseValue / 100);
    }
}
