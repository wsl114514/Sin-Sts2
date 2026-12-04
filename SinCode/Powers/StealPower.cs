using BaseLib.Abstracts;
using MegaCrit.Sts2.Core.CardSelection;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using Sin.SinCode.Api;
using Sin.SinCode.Api.Powers;

namespace Sin.SinCode.Powers;

public class StealPower : SinPower, IHasSecondAmount
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;
    private const string SelectCount = "SelectCount";
    protected override IEnumerable<DynamicVar> CanonicalVars => [new(SelectCount, 0)];

    public int Select
    {
        get => DynamicVars[SelectCount].IntValue;
        set
        {
            DynamicVars[SelectCount].BaseValue = value;
            InvokeDisplayAmountChanged();
        }
    }

    public string GetSecondAmount() => $"{Select}";

    public override async Task AfterPlayerTurnStart(
        PlayerChoiceContext choiceContext,
        Player player
    )
    {
        if (player.Creature != Owner)
        {
            return;
        }

        var allCards = PileType
            .Exhaust.GetPile(player)
            .Cards.Where(c => c.Type is CardType.Attack or CardType.Skill)
            .ToList()
            .TakeRandomUpTo(player.RunState.Rng.CombatCardSelection, Amount)
            .ToList();

        var pref = new CardSelectorPrefs(SelectionScreenPrompt, Math.Min(allCards.Count, Select));
        var cards = await CardSelectCmd.FromSimpleGrid(choiceContext, allCards, player, pref);
        await CardPileCmd.Add(cards, PileType.Hand);
    }
}
