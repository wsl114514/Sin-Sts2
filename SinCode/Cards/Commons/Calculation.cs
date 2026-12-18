using BaseLib.Extensions;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.CardSelection;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using Sin.SinCode.Api.Cards;
using Sin.SinCode.Api.DynamicVars;
using Sin.SinCode.Powers;

namespace Sin.SinCode.Cards.Commons;

public class Calculation() : SinSpendGoldCard(1, CardType.Skill, CardRarity.Common, TargetType.Self)
{
    protected override IEnumerable<DynamicVar> CanonicalVars =>
        [new SpendGoldVar(8), new PowerVar<Theft>(3)];
    public override IEnumerable<CardKeyword> CanonicalKeywords => [CardKeyword.Retain];
    protected override IEnumerable<IHoverTip> AdditionalHoverTips =>
        [HoverTipFactory.FromPower<Theft>()];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await CommonActions.Apply<Theft>(choiceContext, this, cardPlay);
        var discard = PileType.Discard.GetPile(Owner);
        if (discard.Cards.Count == 0)
        {
            return;
        }

        var selected = await CardSelectCmd.FromCombatPile(
            choiceContext,
            discard,
            Owner,
            new CardSelectorPrefs(SelectionScreenPrompt, 1)
        );
        if (selected.FirstOrDefault() is { } card)
        {
            await CardPileCmd.Add(card, PileType.Draw, CardPilePosition.Top);
        }
    }

    protected override void OnUpgrade()
    {
        DynamicVars.Power<Theft>().UpgradeValueBy(2);
    }
}
