namespace Firebot.Infrastructure;

/// <summary>The battle screen's HUD. See UiVariantButton for why most buttons are listed under several roots.</summary>
public static partial class Paths
{
    public static class BattleLoc
    {
        private const string Root = "battleRoot/battleMain/battleCanvas/SafeArea";

        public static class PlayerAvatarLoc
        {
            // The avatar itself is the button that opens the Character screen.
            public const string OpenBtn = BattleLoc.Root + "/topLeftSideUI/playerAvatar";

            public const string CharacterLevel = OpenBtn + "/characterLevelBg/characterLevel";
        }

        public static class LeftSideUINewLoc
        {
            public const string Root = BattleLoc.Root + "/leftSideUINew";

            public const string MailBtn = Root + "/mail";

            // Guessed from Path of Glory's badge. The object exists live (read as hidden on 18 instances,
            // 01/10), but it has never been seen lit: no mail with rewards arrived.
            public const string MailNotification = MailBtn + "/notification";
        }

        // Fallback variant of LeftSideUINewLoc - never seen populated in a live session so far.
        public static class BottomLeftSideUILoc
        {
            private const string Root = BattleLoc.Root + "/bottomLeftSideUI";

            public const string MailBtn = Root + "/mail";

            public const string MailNotification = MailBtn + "/notification";
        }

        /// <summary>
        ///     Badge names on the notification rail - a badge is shown only while its activity has
        ///     something to claim or do. Every name here was confirmed against a live dump of the rail's
        ///     48 badges. The rail sits under Root or FallbackRoot depending on the client.
        /// </summary>
        public static class NotificationsLoc
        {
            public const string Root = LeftSideUINewLoc.Root + "/notifications/Viewport/grid";

            public const string FallbackRoot = BattleLoc.Root + "/leftSideUI/notifications/Viewport/grid";

            public const string OraclesGift = "OraclesGift";

            public const string CheckIn = "CheckIn";

            public const string MysteryBox = "MysteryBox";

            public const string Quests = "Quests";

            public const string FreePickaxes = "FreePickaxes";

            public const string Engineer = "Engineer";

            public const string Expeditions = "Expeditions";

            public const string GuardianTraining = "GuardianTraining";

            public const string OracleRituals = "OracleRituals";

            // Lit with the Oracle's blessings tab while glyphs can pay for a level (Steam-0, 22/10).
            public const string OracleBlessings = "OracleBlessings";

            public const string Experiments = "Experiments";

            public const string WarfrontCampaign = "WarfrontCampaign";

            public const string MapMissions = "MapMissions";

            public const string FirestoneResearch = "FirestoneResearch";

            public const string TemplePrestige = "TemplePrestige";

            public const string MeteoriteResearch = "MeteoriteResearch";

            public const string ScarabGame = "ScarabGame";

            public const string ScarabGameShopFreeToken = "ScarabGameShopFreeToken";

            public const string ArcaneCrystal = "ArcaneCrystal";

            public const string BeerExchange = "BeerExchange";

            public const string TalentAvailable = "TalentAvailable";

            public const string ArenaTokens = "ArenaTokens";

            public const string HallOfHeroes = "HallOfHeroes";

            public const string PiratesPrize = "PiratesPrize";

            public const string ChaosRift = "ChaosRift";

            // Lit while there's Dark Rune to spend in the Chaos Rift supplies shop.
            public const string ChaosRiftSupplies = "ChaosRiftSupplies";

            public const string ForbiddenKnowledge = "ForbiddenKnowledge";

            public const string Awakening = "Awakening";

            public const string Warmachines = "Warmachines";

            public const string ScarabGameMilestones = "ScarabGameMilestones";

            // Lit once the Ancient Coins pay for a vault (Steam-23, 05/11).
            public const string PharaohsVault = "PharaohsVault";

            // Opens Magic Quarters on its Chaos Rift (holy damage) tab.
            public const string GuardianHolyUpgrade = "GuardianHolyUpgrade";

            // The game's badge for a mercenary the Contracts can hire (NotificationType.Mercenaries).
            public const string Mercenaries = "Mercenaries";

            // Lit once a guardian's evolution and the Contracts allow its next rarity (Steam-19, 28/11).
            public const string GuardianRarity = "GuardianRarity";

            // The next three were only seen in the rail dump, never lit yet.
            public const string GuardianEvolution = "GuardianEvolution";

            public const string WarMachinesRarity = "WarMachinesRarity";

            public const string ScarabGameBeastRelease = "ScarabGameBeastRelease";

            // Lit with the bell on Tavern's createArtifactButton (Steam-9, 18/10).
            public const string AncientArtifact = "AncientArtifact";
        }

        public static class RightSideUILoc
        {
            private const string Root = BattleLoc.Root + "/rightSideUI/menuButtons";

            public const string StoreBtn = Root + "/storeButton";

            public const string GuildBtn = Root + "/guildButton";

            public const string TownBtn = Root + "/townButton";

            public const string MapBtn = Root + "/mapButton";

            public const string PathOfGloryBtn = Root + "/pathOfGloryButton";

            public const string PathOfGloryNotification = PathOfGloryBtn + "/notification";

            // Shown after a lost boss: the game doesn't try that boss again until it's pressed.
            public const string FightBossBtn = BattleLoc.Root + "/rightSideUI/fightBossButton";

            public const string EventsBtn = Root + "/eventsButton";

            // One badge for every event: lit while any of them has something to claim.
            public const string EventsNotification = EventsBtn + "/notification";
        }

        public static class BottomRightSideUINewLoc
        {
            private const string Root = BattleLoc.Root + "/bottomRightSideUINew/menuButtons";

            public const string InventoryBtn = Root + "/inventoryButtonUI";

            // Not verified live: assumed from InventoryBtn in the same row.
            public const string PartyBtn = Root + "/partyButtonUI";
        }

        public static class StageProgressionLoc
        {
            private const string Root = BattleLoc.Root + "/topSideUI/stageProgression";

            public const string CurrentStageNumTxt = Root + "/currentStage/stageNum";

            public const string GoBackBtn = Root + "/goBackStage";

            public const string GoForthBtn = Root + "/goForthStage";
        }

        public static class BottomSideUIDesktopLoc
        {
            private const string Root = BattleLoc.Root + "/bottomSideUIDesktop";

            public const string PathOfGloryBtn = Root + "/pathOfGloryButton";

            // Battle Pass has no badge on the notification rail - its button carries its own.
            public const string PathOfGloryNotification = PathOfGloryBtn + "/notification";

            public const string InventoryBtn = Root + "/menuButtons/inventoryButtonUI";

            // Not verified live: assumed from InventoryBtn in the same row.
            public const string PartyBtn = Root + "/menuButtons/partyButtonUI";

            // A direct child here, but under offersLayout in the Mobile variant.
            public const string EventsBtn = Root + "/eventsButton";
        }

        public static class BottomSideUIMobileLoc
        {
            private const string Root = BattleLoc.Root + "/bottomSideUIMobile";

            public const string PathOfGloryBtn = Root + "/offersLayout/pathOfGloryButton";

            public const string PathOfGloryNotification = PathOfGloryBtn + "/notification";

            public const string InventoryBtn = Root + "/menuButtons/inventoryButtonUI";

            public const string PartyBtn = Root + "/menuButtons/partyButtonUI";

            public const string EventsBtn = Root + "/offersLayout/eventsButton";

            public const string EventsNotification = EventsBtn + "/notification";
        }

        public static class BottomSideUINewLoc
        {
            private const string Root = BattleLoc.Root + "/bottomSideUINew/bgBlack";

            public static class LeaderPanelLoc
            {
                private const string Root = BottomSideUINewLoc.Root + "/LeaderPanel/leaderPanelNew";

                public const string LvlUpBtn = Root + "/lvlUpButtonBig";
            }

            public static class HeroSlotsLoc
            {
                public const string Root = BottomSideUINewLoc.Root + "/layout";

                // Relative to a hero slot.
                public const string LvlUpBtn = "/lvlUpButtonBig";
            }

            public static class ChangeLevelUpModeLoc
            {
                public const string Button = BottomSideUINewLoc.Root + "/rightSide/changeLevelUpModeButton";

                public const string Text = Button + "/text";
            }
        }
    }
}
