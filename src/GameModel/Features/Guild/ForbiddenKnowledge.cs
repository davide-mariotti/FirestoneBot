using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Firebot.GameModel.Base;
using Firebot.GameModel.Primitives;
using Firebot.GameModel.Shared;
using Firebot.Infrastructure;
using Il2Cpp;

namespace Firebot.GameModel.Features.Guild;

public static class ForbiddenKnowledge
{
    public static bool IsVisible => new GameElement(Paths.ForbiddenKnowledgeLoc.Root).IsVisible();

    public static IEnumerator OpenKramatakTab => new GameButton(Paths.ForbiddenKnowledgeLoc.KramatakTabBtn).Click();
    public static IEnumerator OpenLedraTab => new GameButton(Paths.ForbiddenKnowledgeLoc.LedraTabBtn).Click();
    public static IEnumerator OpenYamanothTab => new GameButton(Paths.ForbiddenKnowledgeLoc.YamanothTabBtn).Click();

    public static GameButton Node(int index) => new(Paths.ForbiddenKnowledgeLoc.NodeBtn(index));

    /// <summary>
    ///     A board from the game's data, no screen: the god's tomes, its nodes below the board's cap
    ///     (every node has to reach it before it rises by 5), what a level costs, and whether recruiting
    ///     the god is open. Null when it can't be read.
    /// </summary>
    public static (int Tomes, int Open, int Cost, bool Recruit)? Board(DarkGods god) => GameState.Get($"forbidden knowledge {god}", () =>
    {
        var h = GameState.H.ForbiddenKnowledgeHandler;
        var cap = god switch { DarkGods.Ledra => h.ledraSoftCap, DarkGods.Yamanoth => h.yamanothSoftCap, _ => h.kramatakSoftCap };
        var open = 0;
        foreach (var kv in h.darkGodDicts[god])
            if (kv.Value.Item2 < cap)
                open++;
        var tome = god switch
        {
            DarkGods.Ledra => CurrencyCode.TomeOfPowerLedra, DarkGods.Yamanoth => CurrencyCode.TomeOfPowerYamanoth, _ => CurrencyCode.TomeOfPowerKramatak
        };
        var tomes = (int)GameState.H.CurrencyHandler.GetCurrency(tome).Amount;
        return (tomes, open, ForbiddenKnowledgeHandler.upgradeCost,
            h.HasResearchToBuyGod(god) && tomes >= h.GodUnlockResearchCost && !GodRecruited(god));
    });

    // The god as a hero, owned (HeroCode has Ledra, Yamanoth and Kramatak by the same names).
    private static bool GodRecruited(DarkGods god)
    {
        foreach (var hero in GameInitialize.HandlerLoader.HeroDeck.heroes)
            if (hero.characterName == god.ToString())
                return hero.IsUnlocked();
        return false;
    }

    /// <summary>
    ///     The user's rule (28/11): once a board's research is done - every node at GodUnlockResearchReq, the
    ///     game's own HasResearchToBuyGod - and the god isn't a hero yet, its tomes are kept for recruiting it
    ///     (GodUnlockResearchCost, 50) instead of going into the nodes. Null when it can't be read.
    /// </summary>
    public static bool? SavingForGod(DarkGods god) => GameState.Get($"forbidden knowledge saving {god}",
        () => GameState.H.ForbiddenKnowledgeHandler.HasResearchToBuyGod(god) && !GodRecruited(god));

    /// <summary>The research level every node needs and the tomes a recruit costs, for the log.</summary>
    public static string RecruitRule => GameState.GetRef("forbidden knowledge recruit rule", () =>
        $"recruit at research {GameState.H.ForbiddenKnowledgeHandler.GodUnlockResearchReq}, {GameState.H.ForbiddenKnowledgeHandler.GodUnlockResearchCost} tomes");

    /// <summary>The lowest node level on the god's board, for the log.</summary>
    public static int? LowestNode(DarkGods god) => GameState.Get($"forbidden knowledge lowest {god}", () =>
    {
        var lowest = int.MaxValue;
        foreach (var kv in GameState.H.ForbiddenKnowledgeHandler.darkGodDicts[god])
            lowest = Math.Min(lowest, kv.Value.Item2);
        return lowest;
    });

    /// <summary>The node is below the board's cap, from its own component; true when that can't be read.</summary>
    public static bool BelowCap(int index) =>
        GameState.Get("forbidden knowledge node", () =>
            GameElement.FindTransform(Paths.ForbiddenKnowledgeLoc.NodeBtn(index))?.GetComponent<ForbiddenKnowledgeUpgradeInteraction>() is { } n
                ? n.level < n.softCapLevel
                : true) ?? true;

    /// <summary>Buys in the preview a node click opens - a no-op for an already maxed node - then closes it.</summary>
    public static IEnumerator ConfirmUpgrade()
    {
        var upgradeBtn = new GameButton(Paths.ForbiddenKnowledgeLoc.PreviewUpgradeBtn);
        if (upgradeBtn.IsClickable()) yield return upgradeBtn.Click();

        yield return new GameButton(Paths.ForbiddenKnowledgeLoc.PreviewCloseBtn).Click();
    }

    /// <summary>
    ///     Only clickable once the board's research is done and 50 of that god's tomes are on hand. The price
    ///     must show a tome: anything else (gems) is never paid.
    /// </summary>
    public static IEnumerator TryRecruit(Action<string> log = null)
    {
        var recruitBtn = new GameButton(Paths.ForbiddenKnowledgeLoc.RecruitBtn);
        if (!recruitBtn.IsClickable()) yield break;

        var icons = GameElement.FindTransform(Paths.ForbiddenKnowledgeLoc.RecruitBtn)?
            .GetComponentsInChildren<UnityEngine.UI.Image>(true).Where(i => i.sprite != null).Select(i => i.sprite.name).ToList() ?? new List<string>();
        if (!icons.Any(i => i.Contains("tome", StringComparison.OrdinalIgnoreCase)))
        {
            log?.Invoke($"[INFO] Forbidden Knowledge: recruit button ready but its price shows [{string.Join(", ", icons)}], no tome - not clicked.");
            yield break;
        }

        yield return recruitBtn.Click();
        log?.Invoke($"[INFO] Forbidden Knowledge: recruit clicked (price icons [{string.Join(", ", icons)}]).");
    }

    public static IEnumerator Close => new GameButton(Paths.ForbiddenKnowledgeLoc.CloseBtn).Click();
}
