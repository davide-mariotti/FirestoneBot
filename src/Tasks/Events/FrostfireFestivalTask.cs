using System;
using System.Collections;
using Firebot.Core.Tasks;
using Firebot.GameModel.Features.Events;
using Firebot.GameModel.Primitives;
using Firebot.GameModel.Shared;
using Il2Cpp;

namespace Firebot.Tasks.Events;

/// <summary>
///     Frostfire Festival (December, 3.68): one free gift a day, picked from the boxes on the event's
///     screen; seven days of gifts give an avatar. Everything comes from the game's own handler and
///     screen (FrostfireFestivalHandler, FrostfireFestivalMech): the gift's and the Open button's own
///     onClick, then the rewards popup's Accept. The host's offers after a gift are real money: closed,
///     never touched.
/// </summary>
public class FrostfireFestivalTask : BotTask
{
    internal override TaskGroup Group => TaskGroup.Events;

    private static readonly TimeSpan Retry = TimeSpan.FromHours(1);

    private static FrostfireFestivalHandler Handler => GameState.H.FrostfireFestivalHandler;
    private static bool? InProgress => GameState.Get("frostfire in progress", () => Handler.InProgress());
    private static bool? CanClaim => GameState.Get("frostfire can claim", () => Handler.CanClaimNow());
    private static int? Days => GameState.Get("frostfire days", () => Handler.daysClaimed);
    private static bool? Claimed => GameState.Get("frostfire today", () => Handler.todayClaimed);

    // The event's start and end, local time (EventData: s/e are server seconds).
    private static (DateTime? Start, DateTime? End) Dates => GameState.GetRef("frostfire dates", () => Handler.currentEventData) is { } d
        ? (GameState.At(d.s), GameState.At(d.e))
        : (null, null);

    public override IEnumerator Execute()
    {
        NextRunTime = DateTime.Now + Retry;

        if (InProgress != true)
        {
            var (start, end) = Dates;
            Debug($"[INFO] From the game: not running ({(InProgress == null ? "unreadable" : "over or upcoming")}), " +
                  $"event {start:dd/MM HH:mm} - {end:dd/MM HH:mm}.");
            // Upcoming: back at its start rather than every hour.
            if (start is { } s && s > DateTime.Now) NextRunTime = s.AddMinutes(2);
            yield break;
        }

        if (CanClaim != true)
        {
            Debug($"[INFO] From the game: today's gift {(CanClaim == null ? "unreadable" : "already opened")}, {Days} day(s) claimed.");
            if (CanClaim == false) NextRunTime = GameState.NextGameDay ?? DateTime.Now + Retry;
            yield break;
        }

        var before = Days;
        yield return GameMenu.OpenOrClick(MenuName.FrostfireFestival, null, OpenViaCard);
        yield return Poll.Until(() => GameState.IsMenuOpen(MenuName.FrostfireFestival) == true, 20);
        if (GameState.IsMenuOpen(MenuName.FrostfireFestival) != true)
        {
            Debug($"[FAILED] The Frostfire screen didn't open (stack [{GameState.MenuStack}]).");
            yield break;
        }

        // The screen slides in; the gifts are built on open.
        yield return Poll.Until(() => PickGift() != null, 20);
        var box = PickGift();
        if (box == null)
        {
            Debug("[FAILED] No unopened gift on the Frostfire screen.");
            yield return Close();
            yield break;
        }

        var picked = GameState.Get("frostfire select", () =>
        {
            box.clickButton.onClick.Invoke();
            return box.boxNumber;
        });
        // The gift moves to the centre before Open does anything.
        yield return Poll.Until(() => GameState.Get("frostfire selected", () =>
            GameInitialize.MenuLoader.FrostfireFestivalMech.currentSelectedGift?.boxNumber == picked) == true, 20, 0.2f);
        GameState.Get("frostfire open", () =>
        {
            GameInitialize.MenuLoader.FrostfireFestivalMech.openButton.onClick.Invoke();
            return true;
        });

        // The server's reply flips todayClaimed and opens the rewards popup after the box's animation.
        yield return Poll.Until(() => GameState.IsMenuOpen(MenuName.FrostfireRewards) == true, 30);
        yield return Poll.Until(() => Claimed == true, 10);
        Debug($"[INFO] Frostfire gift {picked} opened: claimed today {Claimed}, days {before} -> {Days}.");

        if (GameState.IsMenuOpen(MenuName.FrostfireRewards) == true)
        {
            GameState.Get("frostfire accept", () =>
            {
                GameInitialize.MenuLoader.FrostfireRewardsPopup.GetAcceptButton().GetComponent<UnityEngine.UI.Button>().onClick.Invoke();
                return true;
            });
            yield return Poll.Until(() => GameState.IsMenuOpen(MenuName.FrostfireRewards) != true, 20, 0.2f);
        }

        yield return Close();
        if (Claimed == true) NextRunTime = GameState.NextGameDay ?? DateTime.Now + Retry;
    }

    private static IEnumerator OpenViaCard()
    {
        yield return EventManager.Open;
        yield return EventManager.OpenEvent(new[] { "Frostfire Festival" });
    }

    // The first gift the game hasn't opened yet.
    private static FrostfireGiftInteraction PickGift() => GameState.GetRef("frostfire gifts", () =>
    {
        foreach (var gift in GameInitialize.MenuLoader.FrostfireFestivalMech.gifts)
            if (gift != null && !Handler.IsBoxOpened(gift.boxNumber) && gift.clickButton.interactable)
                return gift;
        return null;
    });

    // Rewards, offers (real money: never bought) and the screen itself, top first.
    private static IEnumerator Close()
    {
        foreach (var menu in new[] { MenuName.FrostfireRewards, MenuName.FrostfireOffers, MenuName.FrostfireFestivalMilestone, MenuName.FrostfireFestival })
        {
            if (GameState.IsMenuOpen(menu) != true) continue;
            GameState.Get($"close {menu}", () =>
            {
                GameState.Core.NavigationControl.CloseLastOnMenuStack();
                return true;
            });
            yield return Poll.Until(() => GameState.IsMenuOpen(menu) != true, 20, 0.2f);
        }
    }
}
