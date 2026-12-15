using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Extensions;
using MegaCrit.Sts2.Core.Factories;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Random;

namespace Sin.SinCode.Api;

public static class SinUtils
{
    public static async Task<IEnumerable<CardPileAddResult>> Transform(
        Player player,
        CardModel original,
        CardPoolModel? cardPool = null,
        Func<CardModel, bool>? filter = null,
        bool onlyOverrideForCurseOrStatus = false
    )
    {
        return await Transform(player, [original], cardPool, filter, onlyOverrideForCurseOrStatus);
    }

    public static async Task<IEnumerable<CardPileAddResult>> Transform(
        Player player,
        CardModel[] originals,
        CardPoolModel? cardPool = null,
        Func<CardModel, bool>? filter = null,
        bool onlyOverrideForCurseOrStatus = false
    )
    {
        var rng = player.RunState.Rng.CombatCardGeneration;
        var results = originals.Select(o => new CardTransformation(
            o,
            GetTransformResult(o, rng, cardPool, filter, onlyOverrideForCurseOrStatus)
        ));
        return await CardCmd.Transform(results, rng);
    }

    public static CardModel GetTransformResult(
        CardModel original,
        Rng rng,
        CardPoolModel? cardPool = null,
        Func<CardModel, bool>? filter = null,
        bool onlyOverrideForCurseOrStatus = false
    )
    {
        var isCurseOrStatus = original.Type is CardType.Curse or CardType.Status;
        if (cardPool is null || (onlyOverrideForCurseOrStatus && !isCurseOrStatus))
        {
            return CardFactory.CreateRandomCardForTransform(original, true, rng);
        }

        var cards = cardPool.AllCards;
        if (filter is not null)
        {
            cards = cards.Where(filter);
        }
        return CardFactory.CreateRandomCardForTransform(original, cards, true, rng);
    }

    public static List<T> TakeRandomUpTo<T>(this List<T> list, Rng rng, int maxCount)
        where T : IComparable<T>
    {
        list.StableShuffle(rng);
        var take = Math.Clamp(maxCount, 0, list.Count);
        return list.GetRange(0, take);
    }

    public static List<T> TakeRandomUpTo<T>(this List<T> list, CardModel cardModel)
        where T : IComparable<T>
    {
        return list.TakeRandomUpTo(
            cardModel.RunState!.Rng.CombatCardSelection,
            cardModel.DynamicVars.Cards.IntValue
        );
    }
}
