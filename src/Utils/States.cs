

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
    public static bool MiniGameCloneActive = false;
    public static bool MiniGameClone = false;

    // школа 
    public static int MiniGameSchoolMaxFails = 2;
    public static bool MiniGameSchoolActive = false;
    public static bool MiniGameSchool = false;

    // прочее
    public static int ChanceofDeath = 0;
    public static bool NoImpLadderDChance = false;
    public static bool AllowColorCommand = false;
    public static bool AllowColorFortegreen = false;
    public static bool disabledChatWinText = false;
    public static bool SameTasks = false;

    public static int selectedPlayer = 0;
}
