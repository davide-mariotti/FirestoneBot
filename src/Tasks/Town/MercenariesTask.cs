using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Firebot.Core.Tasks;
using Firebot.GameModel.Primitives;
using Firebot.GameModel.Shared;
using Firebot.Infrastructure;
using Il2Cpp;
using PirateShip = Firebot.GameModel.Features.Town.PirateShip.PirateShip;
using TownScreen = Firebot.GameModel.Features.Town.Town;

namespace Firebot.Tasks.Town;

/// <summary>
///     Hires a mercenary as soon as the Contracts pay for one (the user's rule, 28/11): Town -> Pirate Ship ->
///     Mercenaries, the first one not owned in the game's own list. The game says when (PirateShipHandler.
///     CanHireMercenary); the buttons come from its objects (MercenariesSubmenu), and the price must show a
///     contract. Contracts are hero and guardian rarity's too: whichever runs first spends them.
/// </summary>
public class MercenariesTask : BotTask
{
    internal override TaskGroup Group => TaskGroup.Town;

    // Mercenaries unlock at character level 30 (guide).
    protected override int MinimumCharacterLevel => 30;

    protected override string NotificationBadgeName => Paths.BattleLoc.NotificationsLoc.Mercenaries;

    private static readonly TimeSpan RecheckDelay = TimeSpan.FromHours(6);

    private static MercenariesSubmenu Submenu => GameState.GetRef("mercenaries submenu", () => GameInitialize.MenuLoader.MercenariesSubmenu);

    private static bool Owned(HeroCode code)
    {
        foreach (var hero in GameInitialize.HandlerLoader.HeroDeck.heroes)
            if (hero.characterName == code.ToString())
                return hero.IsUnlocked();
        return false;
    }

    public override IEnumerator Execute()
    {
        NextRunTime = DateTime.Now + RecheckDelay;

        var can = GameState.Get("mercenary hire", () => GameState.H.PirateShipHandler.CanHireMercenary());
        var price = GameState.Get("mercenary price", () => GameState.H.PirateShipHandler.GetCurrencyForMercenaryPurchase());
        var contracts = GameState.Currency(CurrencyCode.Contract);
        if (can != true)
        {
            Debug($"[INFO] From the game: {contracts} Contracts, a mercenary costs {price} - not opening.");
            yield break;
        }

        yield return TownScreen.Open;
        yield return TownScreen.OpenPirateShip;
        if (GameState.GetRef("pirate ship mercenaries tab", () =>
                GameInitialize.MenuLoader.PirateShipMech.submenusButtonList[(int)PirateShipMech.SubmenuNum.Mercenaries].transform) is { } tab)
            yield return new GameButton(transform: tab).Click();
        yield return Poll.Until(() => Submenu?.mercenaryInteractions?.Count > 0, 10);

        var pick = GameState.Get("mercenary pick", () =>
        {
            foreach (var code in Submenu.allMercenariesCode)
                if (!Owned(code) && Submenu.mercenaryInteractions.ContainsKey(code))
                    return (int)code;
            return -1;
        });
        if (pick is not { } picked || picked < 0)
        {
            Debug("[INFO] Mercenaries: no mercenary left to hire (or the list didn't read).");
            yield return Close();
            yield break;
        }

        var code = (HeroCode)picked;

        // Select its card: its button's listener, or the pointer click when the card has none.
        var card = Submenu.mercenaryInteractions[code];
        var cardButton = new GameButton(transform: card.interactionButton.transform);
        yield return cardButton.Click();
        yield return Poll.Until(() => Submenu.selectedInteraction == card, 3);
        if (Submenu.selectedInteraction != card)
        {
            yield return cardButton.ClickSimulated();
            yield return Poll.Until(() => Submenu.selectedInteraction == card, 3);
        }

        var icons = Submenu.purchaseRect == null ? new List<string>() : Submenu.purchaseRect.GetComponentsInChildren<UnityEngine.UI.Image>(true)
            .Where(i => i.sprite != null && i.gameObject.activeInHierarchy).Select(i => i.sprite.name).ToList();
        var hire = new GameButton(transform: Submenu.hireMercenaryButton.transform);
        if (Submenu.selectedInteraction != card || !hire.IsClickable() || !icons.Any(i => i.Contains("contract", StringComparison.OrdinalIgnoreCase)))
        {
            Debug($"[INFO] Mercenaries: {code} {(Submenu.selectedInteraction == card ? "selected" : "not selected")}, hire " +
                  $"{(hire.IsClickable() ? "ready" : "not clickable")}, price icons [{string.Join(", ", icons)}] - nothing bought.");
            yield return Close();
            yield break;
        }

        yield return hire.Click();
        yield return Poll.Until(() => GameState.Currency(CurrencyCode.Contract) < contracts && Owned(code), 15);
        var hired = GameState.Currency(CurrencyCode.Contract) < contracts && Owned(code);
        Debug(hired
            ? $"[INFO] Mercenaries: hired {code} for {price} Contracts ({contracts} -> {GameState.Currency(CurrencyCode.Contract)})."
            : $"[FAILED] Mercenaries: hire clicked for {code} ({price} Contracts) but neither the Contracts nor the hero moved.");

        // A hire shows the new-hero screen, which closes once its preview has played.
        var heroUnlockClose = new GameButton(Paths.MenusLoc.Root + "/menus/HeroUnlock/closeButton");
        if (hired) yield return Poll.Until(() => heroUnlockClose.IsClickable(), 15);
        if (heroUnlockClose.IsClickable()) yield return heroUnlockClose.Click();

        yield return Close();
    }

    private static IEnumerator Close()
    {
        yield return PirateShip.Close;
        yield return TownScreen.Close;
    }
}
