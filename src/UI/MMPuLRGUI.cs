using InnerNet;
using System;
using System.Linq;
using UnityEngine;
using static mmpul.src.MultiModePlugin;
using static mmpul.src.Utils.States;

namespace mmpul.src.UI;

public class MMPuLGUI : MonoBehaviour
{
    public MMPuLGUI(IntPtr ptr) : base(ptr) { }
    private Rect _windowRect = new(30, 30, 500, 350);
    private Vector2 scrollPos;
    private Vector2 scrollPos2;
    private Color color = new(1f, 1f, 1f);
    private const float SendCooldown = 10f;
    public static byte mmpulverHue = 100;
    public static byte mmpulverHueLast = 100;
    public static bool hideDebug = false;
    private byte menuHue = 0;
    public static bool ShowMenu = true;
    private bool InSettings = false;

    private void Update()
    {
        if (!Enum.TryParse(knopkaDlyaOtkritiyaMenuMMPuL.Value, true, out KeyCode keyCode)) keyCode = KeyCode.F3;
        if (!Enum.TryParse(knopkaDlyaOtpravkiPravil.Value, true, out KeyCode keyCode1)) keyCode1 = KeyCode.F1;
        if (!Enum.TryParse(knopkaDlyaOtpravkiNastroek.Value, true, out KeyCode keyCode2)) keyCode2 = KeyCode.F2;
        if (Input.GetKeyDown(keyCode)) ShowMenu = !ShowMenu;

        if (AmongUsClient.Instance == null) return;

        var host = AmongUsClient.Instance.GetHost();
        if (Input.GetKeyDown(keyCode1) && Time.time >= nextSendTime && host != null && playerVersions.ContainsKey(host.Character?.PlayerId ?? byte.MaxValue))
        {
            nextSendTime = Time.time + 10f;
            SendGMRules();
        }
        if (Input.GetKeyDown(keyCode2) && Time.time >= nextSendTime && AmongUsClient.Instance.AmHost)
        {
            nextSendTime = Time.time + 10f;
            SendGMSettings();
        }
    }

    private void OnGUI()
    {
        menuHue++;
        if (!ShowMenu) return;

        if (menuRgb) color = Color.HSVToRGB(menuHue / 255f, 1f, 1f);
        else color = new Color(1f, 1f, 1f);
        color.a = alpha;
        GUI.backgroundColor = color;
        _windowRect = GUI.Window(676767, _windowRect, (GUI.WindowFunction)DrawWindow, $"MMPuL Reforged {mmpulver}");
    }

    private void DrawWindow(int id)
    {
        if (!menuRemoveBox) GUILayout.BeginVertical(GUI.skin.box);
        else GUILayout.BeginVertical();
        GUILayout.BeginHorizontal();
        if (!InSettings)
        {
            GUILayout.Label("\n    <b><size=16px>Выбор режима</size></b>");
        }
        else
        {
            GUILayout.Label("\n    <b><size=16px>Настройки</size></b>");
        }

        GUILayout.FlexibleSpace();
        if (GUILayout.Button(InSettings ? "Режимы" : "Настройки", GUILayout.Width(75), GUILayout.Height(25))) { InSettings = !InSettings; }
        if (GUILayout.Button("╳", GUILayout.Width(25), GUILayout.Height(25))) ShowMenu = false;
        GUILayout.EndHorizontal();
        GUILayout.Space(20);
        GUILayout.EndVertical();

        GUILayout.BeginHorizontal();
        if (!menuRemoveBox) GUILayout.BeginVertical(GUI.skin.box);
        else GUILayout.BeginVertical();
        scrollPos = GUILayout.BeginScrollView(scrollPos, GUILayout.Width(120));
        if (!InSettings)
        {
            bool can = true;
            try
            {
                bool can0 = AmongUsClient.Instance.AmHost || !AmongUsClient.Instance.IsInGame;
                can = !AmongUsClient.Instance.IsGameStarted && can0;
            }
            catch { }
            if (GUILayout.Button("<size=10px>Стандартный</size>") && can) { GameModeTab = 1; Coroutines.Instance.RpcGM(); }
            if (GUILayout.Button("<size=10px>Мини-игры</size>") && can) { GameModeTab = 2; Coroutines.Instance.RpcGM(); }
            if (GUILayout.Button("<size=10px>Зомби</size>") && can) { GameModeTab = 3; Coroutines.Instance.RpcGM(); }
            if (GUILayout.Button("<size=10px>Картошка</size>") && can) { GameModeTab = 4; Coroutines.Instance.RpcGM(); }
            if (GUILayout.Button("<size=10px>Салки</size>") && can) { GameModeTab = 5; Coroutines.Instance.RpcGM(); }
            if (GUILayout.Button("<size=10px>Море волнуется</size>") && can) { GameModeTab = 6; Coroutines.Instance.RpcGM(); }
            if (GUILayout.Button("<size=10px>FFA</size>") && can) { GameModeTab = 7; Coroutines.Instance.RpcGM(); }
            if (GUILayout.Button("<size=10px>К&П</size>") && can) { GameModeTab = 8; Coroutines.Instance.RpcGM(); }
            if (GUILayout.Button("<size=10px>Забег</size>") && can) { GameModeTab = 9; Coroutines.Instance.RpcGM(); }
            if (GUILayout.Button("<size=10px>Хитман</size>") && can) { GameModeTab = 10; Coroutines.Instance.RpcGM(); }
        }
        else
        {
            if (GUILayout.Button("<size=10px>Окно</size>")) { SettingTab = 1; }
            if (GUILayout.Button("<size=10px>Игра</size>")) { SettingTab = 2; }
            if (GUILayout.Button("<size=10px>Прочее</size>")) { SettingTab = 3; }
        }
        GUILayout.EndScrollView();
        GUILayout.EndVertical();

        GUILayout.FlexibleSpace();

        if (!menuRemoveBox) GUILayout.BeginVertical(GUI.skin.box);
        else GUILayout.BeginVertical();
        scrollPos2 = GUILayout.BeginScrollView(scrollPos2, GUILayout.Width(340));
        if (!InSettings)
        {
            switch (GameModeTab)
            {
                case 1:
                    GUILayout.Label("<b>Стандартный режим</b>");
                    GUILayout.Space(10);
                    MoreImpsMode = GUILayout.Toggle(MoreImpsMode, "Кастомное количество предателей");
                    if (MoreImpsMode)
                    {
                        GUILayout.BeginHorizontal(); 
                        GUILayout.Space(20); 
                        GUILayout.BeginVertical();
                        GUILayout.Label($"Количество предателей: {impcount:F0}");
                        impcount = Mathf.RoundToInt(GUILayout.HorizontalSlider(impcount, 1f, 15f));
                        GUILayout.EndVertical(); GUILayout.EndHorizontal();
                    }
                    ChaosMode = GUILayout.Toggle(ChaosMode, "Хаос режим");
                    if (ChaosMode)
                    {
                        GUILayout.BeginHorizontal(); GUILayout.Space(20); GUILayout.BeginVertical();
                        GUILayout.Label($"Между случайными событиями: {ChaosInterval:F1}s");
                        ChaosInterval = Mathf.Round(GUILayout.HorizontalSlider(ChaosInterval, 0.5f, 15f) / 0.5f) * 0.5f;
                        GUILayout.EndVertical(); GUILayout.EndHorizontal();
                    }
                    SSPartyMode = GUILayout.Toggle(SSPartyMode, "Морф конфузер");
                    if (SSPartyMode)
                    {
                        GUILayout.BeginHorizontal(); GUILayout.Space(20); GUILayout.BeginVertical();
                        SSPartyEveryMode = GUILayout.Toggle(SSPartyEveryMode, "Менять каждый раунд");
                        SSPartySwapMode = GUILayout.Toggle(SSPartySwapMode, "Свап режим (Все меняются обликом)");
                        if (!SSPartySwapMode)
                        {
                            try
                            {
                                var AllPC = PlayerControl.AllPlayerControls;
                                if (selectedPlayer == 0)
                                {
                                    GUILayout.Label("Игрок: Случайный");
                                }
                                else
                                {
                                    PlayerControl player = AllPC[selectedPlayer - 1];
                                    GUILayout.Label($"Игрок: {player.Data.PlayerName}");
                                }
                                selectedPlayer = Mathf.RoundToInt(GUILayout.HorizontalSlider(selectedPlayer, 0, AllPC.Count));
                            }
                            catch { selectedPlayer = 0; }
                        }
                        GUILayout.EndVertical(); GUILayout.EndHorizontal();
                    }
                    break;

                case 2:
                    GUILayout.Label("<b>Мини-игры</b>");
                    GUILayout.Space(10);
                    SameTasks = GUILayout.Toggle(SameTasks, "У всех одинаковые задания");
                    MiniGameClone = GUILayout.Toggle(MiniGameClone, "Мини-игра \"Клон\"");
                    if (MiniGameClone)
                    {
                        GUILayout.BeginHorizontal(); GUILayout.Space(20); GUILayout.BeginVertical();
                        MiniGameSchool = false;
                        GUILayout.Label($"Максимальное кол-во ошибок: {MiniGameCloneMaxFails:F0}");
                        MiniGameCloneMaxFails = Mathf.RoundToInt(GUILayout.HorizontalSlider(MiniGameCloneMaxFails, 0f, 5f));
                        GUILayout.EndVertical(); GUILayout.EndHorizontal();
                    }
                    MiniGameSchool = GUILayout.Toggle(MiniGameSchool, "Мини-игра \"Школа\"");
                    if (MiniGameSchool)
                    {
                        GUILayout.BeginHorizontal(); GUILayout.Space(20); GUILayout.BeginVertical();
                        MiniGameClone = false;
                        GUILayout.Label($"Максимальное кол-во ошибок: {MiniGameSchoolMaxFails:F0}");
                        MiniGameSchoolMaxFails = Mathf.RoundToInt(GUILayout.HorizontalSlider(MiniGameSchoolMaxFails, 0f, 5f));
                        GUILayout.EndVertical(); GUILayout.EndHorizontal();
                    }
                    break;

                case 3:
                    GUILayout.Label("<b>Зомби режим</b>");
                    GUILayout.Space(10);
                    ZombieSpawnImmediately = GUILayout.Toggle(ZombieSpawnImmediately, "Зомби спавнится сразу");
                    GUILayout.Label($"Дистанция заражения: {InfectionDistance:F1}m");
                    InfectionDistance = GUILayout.HorizontalSlider(InfectionDistance, 0.5f, 1.5f);

                    GUILayout.Label($"Авто-победа мирных: {ZombieMatchDuration:F0}s");
                    ZombieMatchDuration = GUILayout.HorizontalSlider(ZombieMatchDuration, 30f, 120f);

                    GUILayout.Label($"Скорость для Зомби: {ZombieSpeedSetting:F2}x");
                    float rawSpeedValue = GUILayout.HorizontalSlider(ZombieSpeedSetting, 0.50f, 3.00f);
                    ZombieSpeedSetting = Mathf.Round(rawSpeedValue / 0.05f) * 0.05f;

                    GUILayout.Label($"Зрение для Зомби: {ZombieVisionSetting:F2}x");
                    float rawVisionValue = GUILayout.HorizontalSlider(ZombieVisionSetting, 0.10f, 2.00f);
                    ZombieVisionSetting = Mathf.Round(rawVisionValue / 0.05f) * 0.05f;
                    break;

                case 4:
                    GUILayout.Label("<b>Горячая картошка</b>");
                    GUILayout.Space(10);

                    GUILayout.Label($"Дистанция передачи: {PotatoTransferDistance:F1}m");
                    PotatoTransferDistance = GUILayout.HorizontalSlider(PotatoTransferDistance, 0.5f, 1.5f);

                    GUILayout.Label($"Время взрыва картошки: {PotatoDetonationTime:F0}s");
                    PotatoDetonationTime = GUILayout.HorizontalSlider(PotatoDetonationTime, 5f, 45f);
                    PotatoDetonationTime = Mathf.Round(PotatoDetonationTime);

                    GUILayout.Label($"Задержка передачи: {PotatoTransferCooldown:F2}s");
                    float rawCd = GUILayout.HorizontalSlider(PotatoTransferCooldown, 0.75f, 1.5f);
                    PotatoTransferCooldown = Mathf.Round(rawCd / 0.05f) * 0.05f;

                    GUILayout.Label($"Длительность матча: {PotatoMatchDuration:F0}s");
                    PotatoMatchDuration = GUILayout.HorizontalSlider(PotatoMatchDuration, 60f, 300f);
                    PotatoMatchDuration = Mathf.Round(PotatoMatchDuration / 10f) * 10f; // Шаг 10 секунд
                    break;

                case 5:
                    GUILayout.Label("<b>Заморозки</b>");
                    GUILayout.Space(10);

                    /* bool isHideNSeek = false;
                    if (GameManager.Instance != null && GameManager.Instance.LogicOptions != null && GameManager.Instance.LogicOptions.currentGameOptions != null)
                    {
                        var gMode = GameManager.Instance.LogicOptions.currentGameOptions.GameMode;
                        if (gMode == GameModes.HideNSeek || gMode == GameModes.SeekFools) isHideNSeek = true;
                    }

                    if (!isHideNSeek)
                    {
                        GUILayout.Label("<b>Режим Заморозки работает только\nв режиме ПРЯТОК (Hide & Seek)!</b>");
                    } */
                    GUILayout.Label($"Дистанция контакта: {FreezeDistance:F1}m");
                    FreezeDistance = GUILayout.HorizontalSlider(FreezeDistance, 0.5f, 1.5f);

                    GUILayout.Label($"Время до смерти во льду: {FreezeDeathTime:F0}s");
                    FreezeDeathTime = Mathf.Round(GUILayout.HorizontalSlider(FreezeDeathTime, 5f, 30f));

                    GUILayout.Label($"Кд заморозки: {TaggerFreezeCooldown:F2}s");
                    float rawTaggerCd = GUILayout.HorizontalSlider(TaggerFreezeCooldown, 0.5f, 5.0f);
                    TaggerFreezeCooldown = Mathf.Round(rawTaggerCd / 0.05f) * 0.05f;

                    GUILayout.Label($"Кд разморозки: {CrewUnfreezeCooldown:F2}s");
                    float rawCrewCd = GUILayout.HorizontalSlider(CrewUnfreezeCooldown, 0.5f, 5.0f);
                    CrewUnfreezeCooldown = Mathf.Round(rawCrewCd / 0.05f) * 0.05f;

                    GUILayout.Label($"Длительность матча: {FreezeMatchDuration:F0}s");
                    FreezeMatchDuration = Mathf.Round(GUILayout.HorizontalSlider(FreezeMatchDuration, 60f, 300f) / 10f) * 10f;

                    GUILayout.Label($"Количество Таггеров: {TaggerCount}");
                    TaggerCount = Mathf.RoundToInt(GUILayout.HorizontalSlider(TaggerCount, 1f, 3f));

                    GUILayout.Label($"Скорость Таггеров: {TaggerSpeedMod:F2}x (множитель)");
                    float rawSpeed = GUILayout.HorizontalSlider(TaggerSpeedMod, 1.00f, 2.00f);
                    TaggerSpeedMod = Mathf.Round(rawSpeed / 0.05f) * 0.05f;
                    break;

                case 6:
                    GUILayout.Label("<b>Море волнуется</b>");
                    GUILayout.Space(10);
                    // 1. Время зеленого света (Шаг: 1)
                    _trafficOnlyOne = GUILayout.Toggle(_trafficOnlyOne, "Побеждает первый выполнивший задания");
                    SameTasks = GUILayout.Toggle(SameTasks, "У всех одинаковые задания");
                    GUILayout.Label($"Время зеленого света: {TrafficGreenDuration:F0}s");
                    TrafficGreenDuration = Mathf.Round(GUILayout.HorizontalSlider(TrafficGreenDuration, 3f, 20f));

                    // 2. Время желтого света (Шаг: 0.05)
                    GUILayout.Label($"Время желтого света: {TrafficYellowDuration:F2}s");
                    float rawYellow = GUILayout.HorizontalSlider(TrafficYellowDuration, 0.25f, 2.00f);
                    TrafficYellowDuration = Mathf.Round(rawYellow / 0.05f) * 0.05f;

                    // 3. Время красного света (Шаг: 1)
                    GUILayout.Label($"Время красного света: {TrafficRedDuration:F0}s");
                    TrafficRedDuration = Mathf.Round(GUILayout.HorizontalSlider(TrafficRedDuration, 3f, 20f));

                    GUILayout.Label($"Длительность матча: {TrafficMatchDuration:F0}s");
                    TrafficMatchDuration = GUILayout.HorizontalSlider(TrafficMatchDuration, 60f, 300f);
                    TrafficMatchDuration = Mathf.Round(TrafficMatchDuration / 10f) * 10f; // Шаг 10 секунд
                    break;

                case 7:
                    GUILayout.Label("<b>FFA (Все против всех)</b>");
                    GUILayout.Space(10);
                    teamFFA = GUILayout.Toggle(teamFFA, "Командный FFA");
                    if (teamFFA)
                    {
                        GUILayout.BeginHorizontal(); GUILayout.Space(20); GUILayout.BeginVertical();
                        int plrs = 15;
                        try { plrs = PlayerControl.AllPlayerControls.Count; } catch { }
                        var (minTeams, maxTeams, strTeams, _) = GetTeamDistribution(selectedTeamsFFA, plrs);
                        GUILayout.Label($"{selectedTeamsFFA} Команд: {strTeams}");
                        selectedTeamsFFA = Math.Min(selectedTeamsFFA, maxTeams);
                        selectedTeamsFFA = (byte)GUILayout.HorizontalSlider(selectedTeamsFFA, minTeams, maxTeams);
                        GUILayout.EndVertical(); GUILayout.EndHorizontal();
                    }
                    break;

                case 8:
                    GUILayout.Label("<b>Копы и Преступники</b>");
                    GUILayout.Space(10);
                    /* bool isHideNSeek2 = false;
                    if (GameManager.Instance != null && GameManager.Instance.LogicOptions != null && GameManager.Instance.LogicOptions.currentGameOptions != null)
                    {
                        var gMode2 = GameManager.Instance.LogicOptions.currentGameOptions.GameMode;
                        if (gMode2 == GameModes.HideNSeek || gMode2 == GameModes.SeekFools) isHideNSeek2 = true;
                    }

                    if (!isHideNSeek2)
                    {
                        GUILayout.Label("<b>Режим Копы и Преступник работает только\nв режиме ПРЯТОК (Hide & Seek)!</b>");
                    } */
                    SameTasks = GUILayout.Toggle(SameTasks, "У всех одинаковые задания");
                    GUILayout.Label($"Дистанция поимки: {CopsCatchDistance:F1}m");
                    CopsCatchDistance = GUILayout.HorizontalSlider(CopsCatchDistance, 0.5f, 1.5f);

                    GUILayout.Label($"Перезарядка поимки: {CopsCatchCooldownDuration:F1}s");
                    CopsCatchCooldownDuration = Mathf.Round(GUILayout.HorizontalSlider(CopsCatchCooldownDuration, 0.5f, 2f) / 0.1f) * 0.1f;

                    GUILayout.Label($"Количество копов: {CopsCount}");
                    CopsCount = Mathf.RoundToInt(GUILayout.HorizontalSlider(CopsCount, 1f, 3f));

                    GUILayout.Label($"Длительность матча: {CopsMatchDuration:F0}s");
                    CopsMatchDuration = Mathf.Round(GUILayout.HorizontalSlider(CopsMatchDuration, 60f, 300f) / 10f) * 10f;
                    break;

                case 9:
                    GUILayout.Label("<b>Забег на скорость</b>");
                    GUILayout.Space(10);
                    GUILayout.Label($"Время на то чтобы добежать до комнаты: {RoomRushTimer}s");
                    RoomRushTimer = Mathf.RoundToInt(GUILayout.HorizontalSlider(RoomRushTimer, 10f, 45f));
                    break;

                case 10:
                    GUILayout.Label("<b>Хитман</b>");
                    GUILayout.Space(10);
                    GUILayout.Label($"Длительность матча: {hitmanMatchDuration}s");
                    hitmanMatchDuration = Mathf.Round(GUILayout.HorizontalSlider(hitmanMatchDuration, 60f, 300f) / 10f) * 10f;
                    break;

                default:
                    break;
            }
        }
        else
        {
            switch (SettingTab)
            {
                case 1:
                    GUILayout.Label("<b>Настройки окна</b>");
                    GUILayout.Space(10);
                    GUILayout.Label("Прозрачность окна: " + alpha);
                    alpha = GUILayout.HorizontalSlider(alpha, 0f, 1f);
                    menuRgb = GUILayout.Toggle(menuRgb, "RGB Подсветка (gay delevoper mod)");
                    menuRemoveBox = GUILayout.Toggle(menuRemoveBox, "Убрать тёмный фон");
                    GUILayout.Space(10);
                    break;

                case 2:
                    GUILayout.Label("<b>Настройки игры</b>");
                    GUILayout.Space(10);
                    GUILayout.BeginHorizontal();
                    if (GUILayout.Button("<b>Начать игру</b>"))
                    {
                        if (AmongUsClient.Instance.AmHost && AmongUsClient.Instance.GameState == InnerNetClient.GameStates.Joined)
                        {
                            AmongUsClient.Instance.SendStartGame();
                        }
                    }
                    if (GUILayout.Button("<b>Закончить игру</b>"))
                    {
                        _zombieGameActive = false;
                        _potatoGameActive = false;
                        _freezeTagGameActive = false;
                        _trafficGameActive = false;
                        _copsGameActive = false;
                        GameManager.Instance.RpcEndGame(GameOverReason.ImpostorDisconnect, false);
                    }
                    GUILayout.EndHorizontal();
                    GUILayout.Space(5);
                    GUILayout.Label($"Шанс смерти при использовании лестницы: {ChanceofDeath}%");
                    ChanceofDeath = Mathf.RoundToInt(GUILayout.HorizontalSlider(ChanceofDeath, 0, 100));
                    NoImpLadderDChance = GUILayout.Toggle(NoImpLadderDChance, "Предатели тоже могут умереть от лестницы");
                    GUILayout.Space(5);
                    AllowColorCommand = GUILayout.Toggle(AllowColorCommand, "Разрешить всем использовать /color");
                    AllowColorFortegreen = GUILayout.Toggle(AllowColorFortegreen, "Разрешить фортегрин в /color");
                    GUILayout.Space(5);
                    bool newFlipSkeld = GUILayout.Toggle(flipSkeld, "Перевернуть карту The Skeld");

                    if (newFlipSkeld != flipSkeld)
                    {
                        flipSkeld = newFlipSkeld;
                        if (AmongUsClient.Instance != null)
                        {
                            var prefabs = AmongUsClient.Instance.ShipPrefabs;
                            (prefabs[3], prefabs[0]) = (prefabs[0], prefabs[3]);
                        }
                    }
                    break;

                case 3:
                    GUILayout.Label("<b>Прочее</b>");
                    ShouldSendModRpc = GUILayout.Toggle(ShouldSendModRpc, "Показывать, что установлен мод");
                    ShouldNoteModInChat = GUILayout.Toggle(ShouldNoteModInChat, "Уведомлять в чате, что установлен мод");
                    GUILayout.Space(10);
                    GUILayout.Label("Дебаг инфо");
                    hideDebug = GUILayout.Toggle(hideDebug, "Скрыть дебаг инфо");
                    if (!hideDebug)
                    {
                        try
                        {
                            if (PlayerControl.LocalPlayer != null)
                            {
                                GUILayout.BeginHorizontal(); GUILayout.Space(20); GUILayout.BeginVertical();
                                GUILayout.Label($"{PlayerControl.LocalPlayer.Data.PlayerName}: {IsPlayerInRoom(PlayerControl.LocalPlayer)}");
                                GUILayout.Label($"{PlayerControl.LocalPlayer.Data.PlayerName}: {HostRoom1SAgo()}");
                                GUILayout.Label($"{PlayerControl.LocalPlayer.Data.PlayerName}: {PlayerControl.LocalPlayer.GetTruePosition()}");
                                GUILayout.Label($"{PlayerControl.LocalPlayer.Data.PlayerName}: {HostPos1SAgo()}");
                                GUILayout.Label($"{PlayerControl.LocalPlayer.Data.PlayerName}: {string.Join(", ", PlayerRooms(PlayerControl.LocalPlayer).Select(room => room.RoomId))}");
                                GUILayout.EndVertical(); GUILayout.EndHorizontal();
                            }
                        }
                        catch { }
                        GUILayout.BeginHorizontal(); GUILayout.Space(20); GUILayout.BeginVertical();
                        GUILayout.Label($"hue:{mmpulverHue} hueLast:{mmpulverHueLast}");
                        GUILayout.EndVertical(); GUILayout.EndHorizontal();
                    }
                    GUILayout.Space(10);
                    if (GUILayout.Button("<b>Сохранить настройки</b>"))
                    {
                        Utils.MMPuLConfig.SaveGameSettings();
                    }
                    var host = AmongUsClient.Instance.GetHost();
                    if (GUILayout.Button(nextSendTime < Time.time ? "<b>Отправить в чат правила выбранного режима</b>" : $"<b>{nextSendTime - Time.time:F1}</b>") && Time.time >= nextSendTime && host != null && playerVersions.ContainsKey(host.Character?.PlayerId ?? byte.MaxValue))
                    {
                        nextSendTime = Time.time + SendCooldown;
                        SendGMRules();
                    }
                    if (GUILayout.Button(nextSendTime < Time.time ? "<b>Отправить в чат настры выбранного режима</b>" : $"<b>{nextSendTime - Time.time:F1}</b>") && Time.time >= nextSendTime && AmongUsClient.Instance.AmHost)
                    {
                        nextSendTime = Time.time + SendCooldown;
                        SendGMSettings();
                    }
                    disabledChatWinText = GUILayout.Toggle(disabledChatWinText, "Отключить отправку победителей в чат");
                    GUILayout.Space(10);
                    GUILayout.Label("Отображение вашей версии мода для других");
                    GUILayout.Space(5);
                    if (mmpulverHue == mmpulverHueLast) GUILayout.Label($"Выбранный цвет: <color=#{HueToHex(mmpulverHue)}>MMPuL {mmpulver}</color>");
                    else GUILayout.Label($"Выбранный цвет: <color=#{HueToHex(mmpulverHue)}>MMPuL Reforged {mmpulver}</color>*");
                    if (unlockmmpulverHue) mmpulverHue = (byte)Mathf.Round(GUILayout.HorizontalSlider(mmpulverHue, 0f, 255f));
                    else mmpulverHue = (byte)Math.Min(Mathf.Round(GUILayout.HorizontalSlider(mmpulverHue, 0f, 255f) / 10f) * 10f, 255f);
                    if (!AmongUsClient.Instance.IsInGame) mmpulverHueLast = mmpulverHue;
                    unlockmmpulverHue = GUILayout.Toggle(unlockmmpulverHue, "Тонкая настройка цвета");
                    break;

                default:
                    GUILayout.Label("<b>Неизвестный режим</b>");
                    GUILayout.Space(10);
                    GUILayout.Label($"ID режима: {GameModeTab}");
                    break;
            }
        }
        GUILayout.EndScrollView();
        GUILayout.EndVertical();
        GUILayout.EndHorizontal();

        GUI.DragWindow();
    }

    Texture2D MakeTex(int width, int height, Color col)
    {
        Color[] pix = new Color[width * height];
        for (int i = 0; i < pix.Length; i++)
            pix[i] = col;

        Texture2D result = new Texture2D(width, height);
        result.SetPixels(pix);
        result.Apply();
        return result;
    }
}

