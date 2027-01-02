

namespace mmpul.src.Utils;

public struct States
{
    // мод меню
    public static byte GameModeTab = 1;
    public static int SettingTab = 1;
    public static bool flipSkeld;
    public static bool unlockmmpulverHue = false;
    public static bool menuRgb = false;
    public static bool menuRemoveBox = false;
    public static float alpha = 0.5f;

    // отображение мода 
    public static bool ShouldSendModRpc;
    public static bool ShouldNoteModInChat;
    public const byte mmpulverX = 1;
    public const byte mmpulverY = 0;
    public const byte mmpulverZ = 0;

    // правила

    public static string RulesTextClassic = "";
    public static string RulesTextClassicHnS = "";
    public static string RulesTextClassicSSParty = "";
    public static string RulesTextClassicChaos = "";
    public static string RulesTextMiniGameClone = "";
    public static string RulesTextMiniGameSchool = "";
    public static string RulesTextZombie = "";
    public static string RulesTextHotPotato = "";
    public static string RulesTextFreezeTag = "";
    public static string RulesTextTraffic = "";
    public static string RulesTextFFA = "";
    public static string RulesTextCNR = "";
    public static string RulesTextRoomRush = "";
    public static string RulesTextHitman = "";

    // классика
    public static int impcount = 1;
    public static bool MoreImpsMode = false;

    public static bool IsChaosActive = false;
    public static bool ChaosMode = false;
    public static float ChaosInterval = 5f; 

    public static bool IsSSPartyActive = false;
    public static bool IsSSPartySwapActive = false;
    public static bool SSPartyMode = false;
    public static bool SSPartyEveryMode = false;
    public static bool SSPartySwapMode = false;
    public static PlayerControl TargetPlayer = null;

    // клон
    public static int MiniGameCloneMaxFails = 2;
    public static bool MiniGameClone = false;

    // школа 
    public static int MiniGameSchoolMaxFails = 2;
    public static bool MiniGameSchool = false;

    // зомби
    public static float InfectionDistance = 1.5f;
    public static float ZombieMatchDuration = 60f;

    public static sbyte _savedImpostorId = -1;
    public static float ZombieSpeedSetting = 1.0f;
    public static float ZombieVisionSetting = 0.25f;
    public static bool ZombieSpawnImmediately = false;

    // hot порошенко
    public static float PotatoTransferDistance = 1.5f;
    public static float PotatoDetonationTime = 15f; 
    public static float PotatoTransferCooldown = 1.0f;
    public static float PotatoMatchDuration = 60f;

    // заморозка
    public static float FreezeDistance = 1.5f;
    public static float FreezeDeathTime = 15f; 
    public static float TaggerFreezeCooldown = 1.5f;
    public static float CrewUnfreezeCooldown = 1.5f;
    public static float FreezeMatchDuration = 90f;
    public static int TaggerCount = 1;
    public static float TaggerSpeedMod = 1.25f;

    // светофор
    public static float TrafficGreenDuration = 5f; 
    public static float TrafficYellowDuration = 0.5f; 
    public static float TrafficRedDuration = 5f;
    public static float TrafficRedDelay = 2f;
    public static float TrafficMatchDuration = 60f;
    public static bool _trafficOnlyOne = false;

    // ffa
    public static bool IsTeamFFAActive = false;
    public static int WinningTeamId = -1;

    // копы и преступники
    public static float CopsCatchDistance = 1.0f;
    public static int CopsCount = 1;
    public static float CopsMatchDuration = 180f;
    public static float CopsCatchCooldownDuration = 0.5f;

    // zabeg lol
    public static bool RoomRushActive = false;
    public static float RoomRushTimer = 20f;

    // хитман
    public static float hitmanMatchDuration = 120f;

    // прочее
    public static int ChanceofDeath = 0;
    public static bool NoImpLadderDChance = false;
    public static bool AllowColorCommand = false;
    public static bool AllowColorFortegreen = false;
    public static bool disabledChatWinText = false;
    public static bool SameTasks = false;

    public static int selectedPlayer = 0;
}
