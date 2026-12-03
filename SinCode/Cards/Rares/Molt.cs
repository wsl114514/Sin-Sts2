using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using Sin.SinCode.Api.Cards;
using STS2RitsuLib;

namespace Sin.SinCode.Cards.Rares;

public class Molt() : SinCard(1, CardType.Skill, CardRarity.Rare, TargetType.Self)
{
    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        var cards = await CommonActions.SelectCards(
            this,
            SelectionScreenPrompt,
            choiceContext,
            PileType.Hand,
            minCount: 0,
            maxCount: RitsuLibFramework.GetMaxHandSize(Owner)
        );
        RitsuLibFramework.GetModPlayerRng(Owner, "", "");
        var copies = cards.Select(c => CombatState!.CreateCard(c, Owner)).ToList();
        foreach (var card in copies)
        {
            card.AddKeyword(CardKeyword.Exhaust);
        }
        await CardPileCmd.Add(copies, PileType.Discard);
    }

    protected override void OnUpgrade()
    {
        AddKeyword(CardKeyword.Retain);
    }
}
