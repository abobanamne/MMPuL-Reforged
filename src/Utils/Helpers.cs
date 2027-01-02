using System.Text;
using System;
using AmongUs.GameOptions;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using static mmpul.src.Utils.States;
using static mmpul.src.MultiModePlugin;
using System.Collections;
using BepInEx.Unity.IL2CPP.Utils.Collections;


namespace mmpul.src.Utils;

public static class Helpers
{
    public record ColorInfo(byte Id, params string[] Aliases);
    public static class ColorHelper
    {
        public static readonly ColorInfo[] Colors =
        {
            new(0, "0", "red", "красн", "красный", "помидор"),
            new(1, "1", "blue", "син", "синий"),
            new(2, "2", "green", "зел", "зеленый", "зелёный"),
            new(3, "3", "pink", "роз", "розовый", "шлюха"),
            new(4, "4", "orange", "оранж", "оранжевый", "трамп"),
            new(5, "5", "yellow", "желт", "жёлт", "желтый", "жёлтый"),
            new(6, "6", "black", "черн", "чёрн", "черный", "чёрный"),
            new(7, "7", "white", "бел", "белый"),
            new(8, "8", "purple", "фиол", "фиолет", "фиолетовый"),
            new(9, "9", "brown", "корич", "коричн", "коричневый", "говно", "какашка"),
            new(10, "10", "cyan", "голуб", "голубой", "бирюзовый", "гей"),
            new(11, "11", "lime", "лайм", "лаймовый", "салат", "салатовый"),
            new(12, "12", "maroon", "бордо", "бордовый", "борода"),
            new(13, "13", "rose", "сирень", "сиреневый"),
            new(14, "14", "banana", "банан", "банановый"),
            new(15, "15", "gray", "сер", "серый"),
            new(16, "16", "tan", "беж", "бежевый"),
            new(17, "17", "coral", "корал", "коралл", "кораловый", "коралловый"),
            new(18, "18", "fortegreen", "forte", "форте", "фортегрин", "???"),
        };

        private static readonly Dictionary<string, byte> AliasMap =
            Colors.SelectMany(c => c.Aliases.Select(alias => new KeyValuePair<string, byte>(alias, c.Id))).ToDictionary(x => x.Key, x => x.Value, StringComparer.OrdinalIgnoreCase);

        public static bool TryGetColor(string input, out byte colorId)
        {
            return AliasMap.TryGetValue(input.Trim(), out colorId);
        }
    }

    public enum GM
    {
        Classic,
        Zombie,
        HotPotato,
        FreezeTag,
        Traffic,
        FFA,
        CNR,
        RoomRush,
        Hitman,
    }

    public static readonly HashSet<(byte Map, SystemTypes Room)> Hallways = new()
    {
        (1, SystemTypes.Decontamination),
        (1, SystemTypes.Balcony),
        (2, SystemTypes.Dropship),
        (2, SystemTypes.Decontamination2),
        (2, SystemTypes.Decontamination3),
        (4, SystemTypes.HallOfPortraits),
        (5, SystemTypes.UpperEngine),
        (5, SystemTypes.Dropship),
    };

    public static readonly Dictionary<byte, Dictionary<SystemTypes, byte>> MapRoomTaskIds = new()
    {

            { 0, new Dictionary<SystemTypes, byte> {
                { SystemTypes.Admin, 0 }, { SystemTypes.Weapons, 2 }, { SystemTypes.UpperEngine, 3 },
                { SystemTypes.MedBay, 5 }, { SystemTypes.Storage, 6 }, { SystemTypes.Reactor, 7 },
                { SystemTypes.LifeSupp, 8 }, { SystemTypes.Cafeteria, 9 }, { SystemTypes.Comms, 10 },
                { SystemTypes.Electrical, 11 }, { SystemTypes.Nav, 12 }, { SystemTypes.Shields, 18 }
            }},
            { 3, new Dictionary<SystemTypes, byte> { // Dleks — аналог Skeld
				{ SystemTypes.Admin, 0 }, { SystemTypes.Weapons, 2 }, { SystemTypes.UpperEngine, 3 },
                { SystemTypes.MedBay, 5 }, { SystemTypes.Storage, 6 }, { SystemTypes.Reactor, 7 },
                { SystemTypes.LifeSupp, 8 }, { SystemTypes.Cafeteria, 9 }, { SystemTypes.Comms, 10 },
                { SystemTypes.Electrical, 11 }, { SystemTypes.Nav, 12 }, { SystemTypes.Shields, 18 }
            }},
            { 1, new Dictionary<SystemTypes, byte> {
                { SystemTypes.Admin, 1 }, { SystemTypes.MedBay, 2 }, { SystemTypes.Reactor, 4 },
                { SystemTypes.Storage, 10 }, { SystemTypes.Greenhouse, 14 }, { SystemTypes.Launchpad, 15 },
                { SystemTypes.Laboratory, 16 }, { SystemTypes.Cafeteria, 19 }, { SystemTypes.Balcony, 20 },
                { SystemTypes.Office, 23 }
            }},
            { 2, new Dictionary<SystemTypes, byte> {
                { SystemTypes.Dropship, 1 }, { SystemTypes.Weapons, 4 }, { SystemTypes.Electrical, 6 },
                { SystemTypes.Specimens, 7 }, { SystemTypes.Storage, 10 }, { SystemTypes.BoilerRoom, 13 },
                { SystemTypes.Comms, 18 }, { SystemTypes.LifeSupp, 24 }
            }},
            { 4, new Dictionary<SystemTypes, byte> {
                { SystemTypes.Electrical, 2 }, { SystemTypes.CargoBay, 9 }, { SystemTypes.MainHall, 11 },
                { SystemTypes.Security, 16 }, { SystemTypes.Lounge, 17 }, { SystemTypes.VaultRoom, 19 },
                { SystemTypes.Cockpit, 20 }, { SystemTypes.Armory, 21 }, { SystemTypes.Comms, 23 },
                { SystemTypes.Medical, 24 }, { SystemTypes.ViewingDeck, 25 }, { SystemTypes.Showers, 33 },
                { SystemTypes.Records, 36 }, { SystemTypes.Kitchen, 40 }
            }},
            { 5, new Dictionary<SystemTypes, byte> {
                { SystemTypes.Lookout, 1 }, { SystemTypes.FishingDock, 4 }, { SystemTypes.Greenhouse, 5 },
                { SystemTypes.UpperEngine, 6 }, { SystemTypes.MiningPit, 9 }, { SystemTypes.Storage, 11 },
                { SystemTypes.Laboratory, 13 }, { SystemTypes.Cafeteria, 17 }, { SystemTypes.Comms, 19 },
                { SystemTypes.SleepingQuarters, 23 }, { SystemTypes.Reactor, 26 }
            }}
    };

    public static readonly Dictionary<byte, Queue<Vector2>> playerBuffers = new();

    public static string HueToHex(byte hue)
    {
        double h = hue / 255.0 * 360.0;

        double s = 1.0;
        double v = 1.0;

        double c = v * s;
        double x = c * (1 - Math.Abs((h / 60.0) % 2 - 1));
        double m = v - c;

        double r = 0, g = 0, b = 0;

        if (h < 60) { r = c; g = x; }
        else if (h < 120) { r = x; g = c; }
        else if (h < 180) { g = c; b = x; }
        else if (h < 240) { g = x; b = c; }
        else if (h < 300) { r = x; b = c; }
        else { r = c; b = x; }

        byte R = (byte)((r + m) * 255);
        byte G = (byte)((g + m) * 255);
        byte B = (byte)((b + m) * 255);

        return $"{R:X2}{G:X2}{B:X2}";
    }

    public static (byte minTeams, byte maxTeams, string strTeams, byte[] teamDistribution) GetTeamDistribution(int selectedTeams, int playerCount)
    {
        playerCount = Mathf.Clamp(playerCount, 0, 15);

        byte minTeams = 2;
        byte maxTeams = (byte)Mathf.Clamp(playerCount, 2, 8);

        int teams = Mathf.Clamp(selectedTeams, minTeams, maxTeams);

        byte[] distribution = new byte[teams];

        int basePlayers = playerCount / teams;
        int remainder = playerCount % teams;

        for (int i = 0; i < teams; i++)
        {
            distribution[i] = (byte)(basePlayers + (i < remainder ? 1 : 0));
        }
        string strTeams = string.Join("<size=10px>vs</size>", distribution);

        return (minTeams, maxTeams, strTeams, distribution);
    }

    public static List<PlainShipRoom> PlayerRooms(PlayerControl player)
    {
        var rooms = new List<PlainShipRoom>();
        if (!player) return rooms;
        if (!ShipStatus.Instance) return rooms;
        foreach (var room in ShipStatus.Instance.AllRooms)
        {
            var area = room.roomArea;
            if (!area) continue;
            if (player.Collider.IsTouching(area)) rooms.Add(room);
        }
        return rooms;
    }
    public static List<PlainShipRoom> RoomsAtPosition(Vector2 worldPosition)
    {
        var rooms = new List<PlainShipRoom>();
        if (!ShipStatus.Instance) return rooms;

        foreach (var room in ShipStatus.Instance.AllRooms)
        {
            var area = room.roomArea;
            if (!area) continue;

            if (area.OverlapPoint(worldPosition))
            {
                rooms.Add(room);
            }
        }
        return rooms;
    }

    public static Vector2 HostPos1SAgo() => GetPosition05SecondsAgo(PlayerControl.LocalPlayer);
    public static Vector2 GetPosition05SecondsAgo(PlayerControl player)
    {
        if (player == null) return Vector2.zero;

        byte id = player.PlayerId;
        if (playerBuffers.TryGetValue(id, out var buffer) && buffer.Count > 0)
        {
            return buffer.Peek();
        }

        return player.GetTruePosition();
    }
    public static Vector2 GetPlayerPosition(PlayerControl player)
    {
        if (player == PlayerControl.LocalPlayer)
        {
            return HostPos1SAgo();
        }
        return player.GetTruePosition();
    }

    public static int GetPlayerColor(PlayerControl player)
    {
        if (player == null) return -1;

        if (TrackedColors.ContainsKey(player.PlayerId))
        {
            return TrackedColors[player.PlayerId];
        }

        return 10;
    }

    public static bool IsPlayerInTargetRoom(PlayerControl player, SystemTypes targetRoom)
    {
        if (player == null || player.Data == null) return false;
        if (player.inVent || player.onLadder || player.inMovingPlat) return false;
        Vector2 pos = GetPlayerPosition(player);
        List<PlainShipRoom> rooms = Helpers.RoomsAtPosition(pos);
        foreach (var room in rooms)
        {
            if (room != null && room.RoomId == targetRoom)
            {
                return true;
            }
        }
        return false;
    }
    public static bool HostRoom1SAgo() => WasPlayerInRoom05SecondsAgo(PlayerControl.LocalPlayer); 
    public static bool WasPlayerInRoom05SecondsAgo(PlayerControl player)
    {
        if (!player) return false;

        RecordPositionsRoutineStart(player);

        Vector2 pastPosition = GetPosition05SecondsAgo(player);

        var rooms = RoomsAtPosition(pastPosition);
        if (rooms.Count == 0) return false;

        foreach (var room in rooms)
        {
            if (!room) continue;
            if (room.RoomId is SystemTypes.Hallway) continue;

            if (Hallways.Contains((GameOptionsManager.Instance.CurrentGameOptions.MapId, room.RoomId))) continue;

            return true;
        }

        return false;
    }
    public static bool IsInRange(PlayerControl p1, PlayerControl p2, float maxDistance)
    {
        if (p1 == null || p2 == null) return false;
        if (p1.Data.IsDead || p2.Data.IsDead) return false;

        if (p1.inVent || p1.onLadder || p1.inMovingPlat || p2.inVent || p2.onLadder || p2.inMovingPlat)
        {
            return false;
        }

        Vector2 pos1;
        if (p1 == PlayerControl.LocalPlayer)
        {
            pos1 = HostPos1SAgo();
        }
        else
        {
            pos1 = p1.GetTruePosition();
        }

        Vector2 pos2;
        if (p2 == PlayerControl.LocalPlayer)
        {
            pos2 = HostPos1SAgo();
        }
        else
        {
            pos2 = p2.GetTruePosition();
        }

        Vector2 vector = pos2 - pos1;
        float magnitude = vector.magnitude;

        if (magnitude > maxDistance) return false;

        bool hitWall = PhysicsHelpers.AnyNonTriggersBetween(pos1, vector.normalized, magnitude, Constants.ShipAndObjectsMask);
        if (hitWall)
        {
            return false;
        }

        return true;
    }
    public static bool IsPlayerInRoom(PlayerControl player)
    {
        if (!player) return false;
        var rooms = PlayerRooms(player);
        if (rooms.Count == 0) return false;
        foreach (var room in rooms)
        {
            if (!room) return false;
            if (room.RoomId is SystemTypes.Hallway) return false;

            if (Hallways.Contains((GameOptionsManager.Instance.CurrentGameOptions.MapId, room.RoomId))) return false;
        }
        return true;
    }

    public static void RecordPositionsRoutineStart(PlayerControl player)
    {
        if (player == null) return;

        byte id = player.PlayerId;
        if (!playerBuffers.ContainsKey(id))
        {
            playerBuffers[id] = new Queue<Vector2>();
            CoroutineManager.Instance.StartCoroutine(RecordPlayerRoutine(player).WrapToIl2Cpp());
        }
    }

    public static IEnumerator RecordPlayerRoutine(PlayerControl player)
    {
        int maxQueueSize = 10;
        byte id = player.PlayerId;

        while (GameManager.Instance != null && AmongUsClient.Instance.GameState == AmongUsClient.GameStates.Started)
        {
            if (player != null && !player.Data.IsDead)
            {
                if (!playerBuffers.TryGetValue(id, out var buffer))
                {
                    buffer = new Queue<Vector2>();
                    playerBuffers[id] = buffer;
                }

                buffer.Enqueue(player.GetTruePosition());

                if (buffer.Count > maxQueueSize)
                {
                    buffer.Dequeue();
                }
            }

            yield return new WaitForSeconds(0.05f);
        }

        playerBuffers.Remove(id);
    }


    public static void SendGMSettings()
    {
        string modeSettings;
        switch (GameModeTab)
        {
            case 1:
                modeSettings = "Настройки режима Классический:\n\n";
                if (MoreImpsMode) modeSettings += $"Кастом кол-во предов: {impcount:F0}\n\n";
                if (ChaosMode) modeSettings += $"Интервал случайных событий: {ChaosInterval:F1}s\n\n";
                if (SSPartyMode) modeSettings += $"Морф конфузер: {SSPartyMode}\nМенять облик каждый раунд: {SSPartyEveryMode}\nСвап: {SSPartySwapMode}";
                SendChatText(modeSettings, false);
                break;

            case 2:
                modeSettings = "Настройки режима Мини-игры:\n\n";
                if (MiniGameClone) modeSettings += $"Клон: макс кол-во ошибок преда: {MiniGameCloneMaxFails:F0}";
                if (MiniGameSchool) modeSettings += $"Школа: макс кол-во ошибок преда: {MiniGameSchoolMaxFails:F0}";
                modeSettings += $"\n\nОдинаковые задания у всех: {SameTasks}";
                SendChatText(modeSettings, false);
                break;

            case 3:
                modeSettings = "Настройки режима Зомби:\n\n";
                modeSettings += $"Зомби спавнится сразу: {ZombieSpawnImmediately}\n";
                modeSettings += $"Дистанция заражения: {InfectionDistance:F1}m\n";
                modeSettings += $"Авто-победа мирных: {ZombieMatchDuration:F0}s\n";
                modeSettings += $"Скорость для Зомби: {ZombieSpeedSetting:F2}x\n";
                modeSettings += $"Зрение для Зомби: {ZombieVisionSetting:F2}x";
                SendChatText(modeSettings, false);
                break;

            case 4:
                modeSettings = "Настройки режима Картошка:\n\n";
                modeSettings += $"Дистанция передачи: {PotatoTransferDistance:F1}m\n";
                modeSettings += $"Время взрыва картошки: {PotatoDetonationTime:F0}s\n";
                modeSettings += $"Задержка передачи: {PotatoTransferCooldown:F2}s\n";
                modeSettings += $"Длительность матча: {PotatoMatchDuration:F0}s";
                SendChatText(modeSettings, false);
                break;

            case 5:
                modeSettings = "Настройки режима Заморозки:\n\n";
                modeSettings += $"Дистанция контакта: {FreezeDistance:F1}m\n";
                modeSettings += $"Время до смерти во льду: {FreezeDeathTime:F0}s\n";
                modeSettings += $"Кд заморозки (Таггер): {TaggerFreezeCooldown:F2}s\n";
                modeSettings += $"Кд разморозки (Мирн): {CrewUnfreezeCooldown:F2}s\n";
                modeSettings += $"Длительность матча: {FreezeMatchDuration:F0}s\n";
                modeSettings += $"Количество Таггеров: {TaggerCount}\n";
                modeSettings += $"Скорость Таггеров (множитель): {TaggerSpeedMod:F2}x";
                SendChatText(modeSettings, false);
                break;

            case 6:
                modeSettings = "Настройки режима Светофор:\n\n";
                modeSettings += $"Время зеленого света: {TrafficGreenDuration:F0}s\n";
                modeSettings += $"Время желтого света: {TrafficYellowDuration:F2}s\n";
                modeSettings += $"Время красного света: {TrafficRedDuration:F0}s\n";
                modeSettings += $"Длительность матча: {TrafficMatchDuration:F0}s\n";
                modeSettings += $"Побеждает первый выполнивший задания: {_trafficOnlyOne}\n\n";
                modeSettings += $"Одинаковые задания у всех: {SameTasks}";
                SendChatText(modeSettings, false);
                break;

            case 7:
                modeSettings = "Настройки режима FFA:\n\n";
                modeSettings += $"Командный ФФА: {teamFFA}\n";
                if (teamFFA) modeSettings += $"Команд: {selectedTeamsFFA}";
                SendChatText(modeSettings, false);
                break;

            case 8:
                modeSettings = "Настройки режима Копы и Преступники:\n\n";
                modeSettings += $"Дистанция поимки: {CopsCatchDistance:F1}m\n";
                modeSettings += $"Перезарядка поимки: {CopsCatchCooldownDuration:F1}s\n";
                modeSettings += $"Количество копов: {CopsCount}\n";
                modeSettings += $"Длительность матча: {CopsMatchDuration:F0}s\n\n";
                modeSettings += $"Одинаковые задания у всех: {SameTasks}";
                SendChatText(modeSettings, false);
                break;

            case 9:
                modeSettings = "Настройки режима Забег На Скорость:\n\n";
                modeSettings += $"Время на то чтобы добежать до комнаты: {RoomRushTimer}s";
                SendChatText(modeSettings, false);
                break;

            case 10:
                modeSettings = "Настройки режима Хитман:\n\n";
                modeSettings += $"Длительность матча: {hitmanMatchDuration:F0}s";
                SendChatText(modeSettings, false);
                break;

            default:
                break;
        }
    }
    public static void SendGMRules()
    {
        switch (GameModeTab)
        {
            case 1:
                if (!ChaosMode && !SSPartyMode)
                {
                    if (GameManager.Instance.LogicOptions.currentGameOptions.GameMode == GameModes.HideNSeek || GameManager.Instance.LogicOptions.currentGameOptions.GameMode == GameModes.SeekFools) SendChatText(RulesTextClassicHnS, true);
                    else SendChatText(RulesTextClassic, true);
                }
                if (ChaosMode) SendChatText(RulesTextClassicChaos, true);
                if (SSPartyMode) SendChatText(RulesTextClassicSSParty, true);
                break;

            case 2:
                if (MiniGameClone) SendChatText(RulesTextMiniGameClone, true);
                if (MiniGameSchool) SendChatText(RulesTextMiniGameSchool, true);
                break;

            case 3:
                SendChatText(RulesTextZombie, true);
                break;

            case 4:
                SendChatText(RulesTextHotPotato, true);
                break;

            case 5:
                SendChatText(RulesTextFreezeTag, true);
                break;

            case 6:
                SendChatText(RulesTextTraffic, true);
                break;

            case 7:
                SendChatText(RulesTextFFA, true);
                break;

            case 8:
                SendChatText(RulesTextCNR, true);
                break;

            case 9:
                SendChatText(RulesTextRoomRush, true);
                break;

            case 10:
                SendChatText(RulesTextHitman, true);
                break;
        }
    }
    public static void SendChatText(string text, bool splitBySpaces)
    {
        if (string.IsNullOrEmpty(text))
            return;

        if (PlayerControl.LocalPlayer == null)
            return;

        const int MaxLength = 120;

        int digitCount = 0;

        foreach (char c in text)
        {
            if (char.IsDigit(c))
                digitCount++;
        }

        if (digitCount >= 6)
        {
            string normalDigits = "0123456789";
            string circledDigits = "０１２３４５６７８９";

            StringBuilder converted = new(text.Length);

            foreach (char c in text)
            {
                int index = normalDigits.IndexOf(c);

                if (index >= 0)
                    converted.Append(circledDigits[index]);
                else
                    converted.Append(c);
            }

            text = converted.ToString();
        }

        char separator = splitBySpaces ? ' ' : '\n';

        string[] parts = text.Split(
            new char[] { separator },
            StringSplitOptions.None
        );

        List<string> messages = new();

        StringBuilder currentMessage = new();

        foreach (string part in parts)
        {
            if (part.Length > MaxLength)
            {
                if (currentMessage.Length > 0)
                {
                    messages.Add(currentMessage.ToString());
                    currentMessage.Clear();
                }

                for (int i = 0; i < part.Length; i += MaxLength)
                {
                    int length = Math.Min(MaxLength, part.Length - i);
                    messages.Add(part.Substring(i, length));
                }

                continue;
            }

            int additionalLength = part.Length;

            if (currentMessage.Length > 0)
                additionalLength++;

            if (currentMessage.Length + additionalLength > MaxLength)
            {
                messages.Add(currentMessage.ToString());
                currentMessage.Clear();
            }

            if (currentMessage.Length > 0)
                currentMessage.Append(separator);

            currentMessage.Append(part);
        }

        if (currentMessage.Length > 0)
            messages.Add(currentMessage.ToString());

        foreach (string message in messages)
        {
            PlayerControl.LocalPlayer.RpcSendChat(message);
        }

        if (ShouldNoteModInChat) PlayerControl.LocalPlayer.RpcSendChat($"Лобби модифицированно модом MMPuL Reforged {mmpulver}");
    }
    public static void BuildChatWinText(string impP, string crwP, GM gm, bool teamwin, bool discon)
    {
        ChatWinText = "";
        switch (gm)
        {
            case GM.Classic:
                if (discon)
                {
                    ChatWinText += $"Предатели вышли:\n\nМирные:\n{crwP}\nПредатели:\n{impP}";
                }
                else
                {
                    if (teamwin) ChatWinText += $"Предатели победили:\n\nПредатели:\n{impP}\nМирные:\n{crwP}";
                    else ChatWinText += $"Мирные победили:\n\nМирные:\n{crwP}\nПредатели:\n{impP}";
                }
                break;
            case GM.Zombie:
                if (discon)
                {
                    ChatWinText += $"Зомби вышли:\n\nМирные:\n{crwP}\nЗомби:\n{impP}";
                }
                else
                {
                    if (teamwin) ChatWinText += $"Зомби победили:\n\nЗомби:\n{impP}";
                    else ChatWinText += $"Мирные победили:\n\nМирные:\n{crwP}\nЗомби:\n{impP}";
                }
                break;
            case GM.HotPotato:
                if (teamwin) ChatWinText += $"Итоги Картошки:\n\nПобедитель:\n{impP}\nВзорвались:\n{crwP}";
                break;
            case GM.FreezeTag:
                if (discon)
                {
                    ChatWinText += $"Таггеры вышли:\n\nМирные:\n{crwP}\nТаггеры:\n{impP}";
                }
                else
                {
                    if (teamwin) ChatWinText += $"Таггеры победили:\n\nТаггеры:\n{impP}\nМирные:\n{crwP}";
                    else ChatWinText += $"Мирные победили:\n\nМирные:\n{crwP}\nТаггеры:\n{impP}";
                }
                break;
            case GM.Traffic:
                if (teamwin) ChatWinText += $"Итоги Светофора:\n\nПобедители:\n{impP}\nПроигравшие:\n{crwP}";
                break;
            case GM.FFA:
                if (IsTeamFFAActive) { ChatWinText += $"Итоги командного ФФА:\n\nПобедители:\n{impP}\nПроигравшие:\n{crwP}"; break; }
                if (teamwin) ChatWinText += $"Итоги ФФА:\n\nПобедитель:\n{impP}\nПроигравшие:\n{crwP}";
                break;
            case GM.CNR:
                if (discon)
                {
                    ChatWinText += $"Копы вышли:\n\nПреступники:\n{crwP}\nКопы:\n{impP}";
                }
                else
                {
                    if (teamwin) ChatWinText += $"Копы победили:\n\nКопы:\n{impP}\nПреступники:\n{crwP}";
                    else ChatWinText += $"Приступники победили:\n\nПреступники:\n{crwP}\nКопы:\n{impP}";
                }
                break;
            case GM.RoomRush:
                if (teamwin) ChatWinText += $"Итоги Забега:\n\nПобедитель:\n{impP}\nПроигравшие:\n{crwP}";
                break;

            case GM.Hitman:
                if (discon)
                {
                    ChatWinText += $"Время вышло:\n\nЖивые:\n{impP}\nМертвые:\n{crwP}";
                }
                else
                {
                    if (teamwin) ChatWinText += $"Итоги Хитмана:\n\nПобедитель:\n{impP}\nПроигравшие:\n{crwP}";
                }
                break;
        }
    }

    public static void SetPlayerColorSecure(PlayerControl player, byte colorId)
    {
        if (player == null) return;

        try
        {
            bool isMe = player.PlayerId == PlayerControl.LocalPlayer.PlayerId;
            if (colorId == 2)
            {
                if (isMe)
                {
                    GameManager.Instance.LogicOptions.currentGameOptions.SetFloat(FloatOptionNames.CrewLightMod, ZombieVisionSetting);
                    GameManager.Instance.LogicOptions.currentGameOptions.SetFloat(FloatOptionNames.PlayerSpeedMod, ZombieSpeedSetting);
                }
                else
                {
                    IGameOptions publicOptions = CustomNetworkHelper.CreateCloneOptions(GameManager.Instance.LogicOptions.currentGameOptions);

                    publicOptions.SetFloat(FloatOptionNames.CrewLightMod, ZombieVisionSetting); // Ослепление
                    publicOptions.SetFloat(FloatOptionNames.PlayerSpeedMod, ZombieSpeedSetting); // Динамическая скорость из GUI!

                    CustomNetworkHelper.SendPrivateOptions(publicOptions, player.OwnerId);
                }
            }
            if (GameModeTab == 4)
            {
                float baseSpeed = SavedLobbyOptionsBackup != null ? SavedLobbyOptionsBackup.GetFloat(FloatOptionNames.PlayerSpeedMod)
                    : GameManager.Instance.LogicOptions.currentGameOptions.GetFloat(FloatOptionNames.PlayerSpeedMod);

                if (colorId == 4) 
                {
                    float targetSpeed = Math.Min(baseSpeed * 1.25f, 3.0f); ;

                    if (isMe)
                    {
                        GameManager.Instance.LogicOptions.currentGameOptions.SetFloat(FloatOptionNames.PlayerSpeedMod, targetSpeed);
                    }
                    else
                    {
                        IGameOptions publicOptions = CustomNetworkHelper.CreateCloneOptions(GameManager.Instance.LogicOptions.currentGameOptions);
                        publicOptions.SetFloat(FloatOptionNames.PlayerSpeedMod, targetSpeed);
                        CustomNetworkHelper.SendPrivateOptions(publicOptions, player.OwnerId);
                    }
                }
                else if (colorId == 10)
                {
                    if (isMe)
                    {
                        GameManager.Instance.LogicOptions.currentGameOptions.SetFloat(FloatOptionNames.PlayerSpeedMod, baseSpeed);
                    }
                    else
                    {
                        IGameOptions publicOptions = CustomNetworkHelper.CreateCloneOptions(GameManager.Instance.LogicOptions.currentGameOptions);
                        publicOptions.SetFloat(FloatOptionNames.PlayerSpeedMod, baseSpeed);
                        CustomNetworkHelper.SendPrivateOptions(publicOptions, player.OwnerId);
                    }
                }
            }
            if (GameModeTab == 5)
            {
                float baseSpeed = SavedLobbyOptionsBackup != null ? SavedLobbyOptionsBackup.GetFloat(FloatOptionNames.PlayerSpeedMod)
                    : GameManager.Instance.LogicOptions.currentGameOptions.GetFloat(FloatOptionNames.PlayerSpeedMod);

                float targetSpeed = baseSpeed;

                if (colorId == 0) 
                {
                    targetSpeed = Math.Min(baseSpeed * TaggerSpeedMod, 3.0f);
                }
                else if (colorId == 10) 
                {
                    targetSpeed = 0.1e-10f;
                }
                else if (colorId == 11) 
                {
                    targetSpeed = baseSpeed;
                }

                if (isMe)
                {
                    GameManager.Instance.LogicOptions.currentGameOptions.SetFloat(FloatOptionNames.PlayerSpeedMod, targetSpeed);
                }
                else
                {
                    IGameOptions publicOptions = CustomNetworkHelper.CreateCloneOptions(GameManager.Instance.LogicOptions.currentGameOptions);
                    publicOptions.SetFloat(FloatOptionNames.PlayerSpeedMod, targetSpeed);
                    CustomNetworkHelper.SendPrivateOptions(publicOptions, player.OwnerId);
                }
            }
            if (GameModeTab == 8)
            {
                float baseSpeed = SavedLobbyOptionsBackup != null ? SavedLobbyOptionsBackup.GetFloat(FloatOptionNames.PlayerSpeedMod)
                    : GameManager.Instance.LogicOptions.currentGameOptions.GetFloat(FloatOptionNames.PlayerSpeedMod);

                float targetSpeed = baseSpeed;

                if (colorId == 1) 
                {
                    targetSpeed = Math.Min(baseSpeed * 1.2f, 3.0f);
                }
                else if (colorId == 5)
                {
                    targetSpeed = 0.1e-10f;
                }
                else if (colorId == 6)
                {
                    targetSpeed = baseSpeed;
                }

                if (isMe)
                {
                    GameManager.Instance.LogicOptions.currentGameOptions.SetFloat(FloatOptionNames.PlayerSpeedMod, targetSpeed);
                }
                else
                {
                    IGameOptions publicOptions = CustomNetworkHelper.CreateCloneOptions(GameManager.Instance.LogicOptions.currentGameOptions);
                    publicOptions.SetFloat(FloatOptionNames.PlayerSpeedMod, targetSpeed);
                    CustomNetworkHelper.SendPrivateOptions(publicOptions, player.OwnerId);
                }
            }
            player.RpcSetColor(colorId);
            UnityEngine.Debug.Log($"[MMPuL Reforged] {player.Data.PlayerName} got color {colorId}");
            TrackedColors[player.PlayerId] = colorId;
        }
        catch (Exception e)
        {
            UnityEngine.Debug.Log("[MMPuL Reforged] SCS Error: " + e.Message);
        }
    }

}
