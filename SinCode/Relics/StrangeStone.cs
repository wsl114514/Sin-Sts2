using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Rooms;
using MegaCrit.Sts2.Core.Saves.Runs;
using Sin.SinCode.Api.Relics;
using Sin.SinCode.Cards.Tokens;

namespace Sin.SinCode.Relics;

public class StrangeStone : SinRelic
{
    private const string _elitesKey = "Elites";

    private int _elitesDefeated;
    public override RelicRarity Rarity => RelicRarity.Common;

    public override async Task AfterPlayerTurnStart(
        PlayerChoiceContext choiceContext,
        Player player
    )
    {
        if (player != Owner || Status != RelicStatus.Active)
        {
            return;
        }
        await CardPileCmd.Add(Owner.RunState.CreateCard<OddStone>(Owner), PileType.Hand);
        Status = RelicStatus.Normal;
    }

    public override bool ShowCounter => true;

    public override int DisplayAmount => ElitesDefeated;

    protected override IEnumerable<DynamicVar> CanonicalVars => [new(_elitesKey, 3)];

    [SavedProperty]
    public int ElitesDefeated
    {
        get { return _elitesDefeated; }
        set
        {
            AssertMutable();
            _elitesDefeated = value;
            InvokeDisplayAmountChanged();
        }
    }

    public override async Task AfterCombatVictory(CombatRoom room)
    {
        if (room.RoomType != RoomType.Elite)
        {
            return;
        }
        ElitesDefeated++;
        Flash();
        if (ElitesDefeated < DynamicVars[_elitesKey].BaseValue)
        {
            return;
        }
        await RelicCmd.Replace(this, ModelDb.Relic<FlawlessGem>().ToMutable());
    }

    public override Task BeforeCombatStart()
    {
        Status = RelicStatus.Active;
        return Task.CompletedTask;
    }
}
