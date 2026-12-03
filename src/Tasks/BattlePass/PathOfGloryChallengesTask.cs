using System;
using System.Collections;
using System.Linq;
using Firebot.Core.Tasks;
using Firebot.GameModel.Features.Guild;
using Firebot.GameModel.Shared;
using Firebot.Tasks.Events;
using Firebot.Tasks.Town;

namespace Firebot.Tasks.BattlePass;

/// <summary>
///     The Path of Glory's daily and weekly challenges (BATTLEPASS_PLAN.md), read from the game: each one
///     an event action can do gets exactly what it misses, with the same rules (EventChallengeActions: a
///     daily quest's resource waits for that quest). The user's two exceptions (02/12): the guild
///     donation only in BABA YAGA, and no Personal Tree upgrade once the tree is at 50. The kill-with-a-hero
///     challenges are FormationTask's; the rest count on their own from the other tasks.
/// </summary>
public class PathOfGloryChallengesTask : BotTask
{
    internal override TaskGroup Group => TaskGroup.Character;

    private const string DonatingGuild = "BABA YAGA";

    private static readonly TimeSpan Recheck = TimeSpan.FromHours(1);

    // Leftovers of a run that did something: the game's progress is local and immediate.
    private static readonly TimeSpan AfterSteps = TimeSpan.FromMinutes(5);

    // A run that did nothing (resources short, a quest not done yet) isn't repeated while the progress
    // stays the same, for at most this long.
    private static readonly TimeSpan MaxQuiet = TimeSpan.FromHours(3);
    private string _quietKey;
    private DateTime _quietSince;
    private bool _described;

    // 40 tavern plays at ~4 s, 50 sales, 30 crystal hits: one challenge alone can take minutes.
    internal override float? MaxRuntimeSeconds => 900;

    public override IEnumerator Execute()
    {
        NextRunTime = DateTime.Now + Recheck;

        var all = GameState.BattlePassChallenges;
        if (all == null)
        {
            Debug("[INFO] From the game: the pass challenges didn't read.");
            yield break;
        }

        var open = all.Where(c => !c.Completed && c.Done < c.Target).ToList();
        Debug($"[INFO] From the game: {all.Count(c => c.Completed)}/{all.Count} unlocked challenges done; open: " +
              (open.Count == 0 ? "none" : string.Join(", ", open.Select(c => $"{c.Code} {c.Done}/{c.Target}"))) + ".");
        // Once a session: what the open questions of the plan (section 5) are read from.
        if (!_described)
            Debug($"[INFO] From the game: kill challenges {GameState.BattlePassKillDescribe}, hero for the formation " +
                  $"{GameState.BattlePassKillHero ?? "-"}, guild '{GameState.GuildName}'.");

        var todo = open.Where(c => c.Kind != ChallengeKind.NotHandled && !Skipped(c.Kind, c.Code)).ToList();
        _described = true;
        var key = string.Join(", ", todo.Select(c => $"{c.Code} {c.Done}"));
        if (todo.Count == 0 || (key == _quietKey && DateTime.Now - _quietSince < MaxQuiet)) yield break;

        var steps = 0;
        foreach (var c in todo)
        {
            var done = 0;
            var action = EventChallengeActions.Complete(new Challenge(c.Kind, c.Done, c.Target), n => done = n);
            if (action == null) continue;
            yield return action;
            Debug($"[INFO] {c.Code} {c.Done}/{c.Target}: {done} step(s) done.");
            steps += done;
        }

        if (steps > 0)
        {
            _quietKey = null;
            NextRunTime = DateTime.Now + AfterSteps;
        }
        else
        {
            _quietKey = key;
            _quietSince = DateTime.Now;
        }
    }

    private bool Skipped(ChallengeKind kind, string code)
    {
        var skip = kind switch
        {
            ChallengeKind.GuildDonation when !string.Equals(GameState.GuildName?.Trim(), DonatingGuild, StringComparison.OrdinalIgnoreCase) =>
                $"guild '{GameState.GuildName}' isn't {DonatingGuild}",
            ChallengeKind.TreeOfLifeUpgrades when TreeOfLife.PersonalLevel >= WarMachinesTask.TreeLevelFirst =>
                $"Personal Tree at {TreeOfLife.PersonalLevel}: the tokens go to the War Machines",
            _ => null
        };
        if (skip != null && !_described) Debug($"[INFO] {code}: skipped, {skip}.");
        return skip != null;
    }
}
