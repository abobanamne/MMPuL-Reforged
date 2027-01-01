using mmpul.src.UI;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Reflection;
using System.Text;
using UnityEngine;
using static mmpul.src.MultiModePlugin;
using static mmpul.src.Utils.States;


namespace mmpul.src.Utils;

public static class ConfigManager
{
    private static readonly Dictionary<string, string> Data = new(StringComparer.OrdinalIgnoreCase);

    private static readonly object LockObject = new();

    public static string FolderPath { get; private set; }
    public static string FilePath { get; private set; }

    public static void SaveGameSettings()
    {
        SetBool("hideDebug", MMPuLRGUI.hideDebug);
        SetFloat("alpha", alpha);
        SetBool("menuRgb", menuRgb);
        SetBool("menuRemoveBox", menuRemoveBox);
        SetInt("ChanceofDeath", ChanceofDeath);
        SetInt("mmpulverHue", MMPuLRGUI.mmpulverHue);
        SetBool("disabledChatWinText", disabledChatWinText);
        SetBool("AllowColorCommand", AllowColorCommand);
        SetBool("AllowColorFortegreen", AllowColorFortegreen);
        SetBool("unlockmmpulverHue", unlockmmpulverHue);

        SetBool("MoreImpsMode", MoreImpsMode);
        SetInt("impcount", impcount);

        SetBool("ChaosMode", ChaosMode);
        SetFloat("ChaosInterval", ChaosInterval);

        SetBool("SSPartyMode", SSPartyMode);
        SetBool("SSPartyEveryMode", SSPartyEveryMode);
        SetBool("SSPartySwapMode", SSPartySwapMode);

        SetBool("SameTasks", SameTasks);
        SetBool("MiniGameClone", MiniGameClone);
        SetInt("MiniGameCloneMaxFails", MiniGameCloneMaxFails);
        SetBool("MiniGameSchool", MiniGameSchool);
        SetInt("MiniGameSchoolMaxFails", MiniGameSchoolMaxFails);

        SetBool("ZombieSpawnImmediately", ZombieSpawnImmediately);
        SetFloat("InfectionDistance", InfectionDistance);
        SetFloat("ZombieMatchDuration", ZombieMatchDuration);
        SetFloat("ZombieSpeedSetting", ZombieSpeedSetting);
        SetFloat("ZombieVisionSetting", ZombieVisionSetting);

        SetFloat("PotatoTransferDistance", PotatoTransferDistance);
        SetFloat("PotatoDetonationTime", PotatoDetonationTime);
        SetFloat("PotatoTransferCooldown", PotatoTransferCooldown);
        SetFloat("PotatoMatchDuration", PotatoMatchDuration);

        SetFloat("FreezeDistance", FreezeDistance);
        SetFloat("FreezeDeathTime", FreezeDeathTime);
        SetFloat("TaggerFreezeCooldown", TaggerFreezeCooldown);
        SetFloat("CrewUnfreezeCooldown", CrewUnfreezeCooldown);
        SetFloat("FreezeMatchDuration", FreezeMatchDuration);
        SetInt("TaggerCount", TaggerCount);
        SetFloat("TaggerSpeedMod", TaggerSpeedMod);

        SetBool("_trafficOnlyOne", _trafficOnlyOne);
        SetFloat("TrafficGreenDuration", TrafficGreenDuration);
        SetFloat("TrafficYellowDuration", TrafficYellowDuration);
        SetFloat("TrafficRedDuration", TrafficRedDuration);
        SetFloat("TrafficMatchDuration", TrafficMatchDuration);

        SetBool("teamFFA", teamFFA);
        SetInt("selectedTeamsFFA", selectedTeamsFFA);


        SetFloat("CopsCatchDistance", CopsCatchDistance);
        SetFloat("CopsCatchCooldownDuration", CopsCatchCooldownDuration);
        SetInt("CopsCount", CopsCount);
        SetFloat("CopsMatchDuration", CopsMatchDuration);

        SetFloat("RoomRushTimer", RoomRushTimer);

        SetFloat("hitmanMatchDuration", hitmanMatchDuration);

        SetString("RulesTextClassic", RulesTextClassic);
        SetString("RulesTextClassicHnS", RulesTextClassicHnS);
        SetString("RulesTextClassicChaos", RulesTextClassicChaos);
        SetString("RulesTextClassicSSParty", RulesTextClassicSSParty);
        SetString("RulesTextMiniGameClone", RulesTextMiniGameClone);
        SetString("RulesTextMiniGameSchool", RulesTextMiniGameSchool);
        SetString("RulesTextZombie", RulesTextZombie);
        SetString("RulesTextHotPotato", RulesTextHotPotato);
        SetString("RulesTextFreezeTag", RulesTextFreezeTag);
        SetString("RulesTextTraffic", RulesTextTraffic);
        SetString("RulesTextFFA", RulesTextFFA);
        SetString("RulesTextCNR", RulesTextCNR);
        SetString("RulesTextRoomRush", RulesTextRoomRush);
        SetString("RulesTextHitman", RulesTextHitman);

        Save();
    }

    public static void LoadGameSettings()
    {
        MMPuLRGUI.hideDebug = GetBool("hideDebug", false);
        alpha = GetFloat("alpha", 0.5f);
        menuRgb = GetBool("menuRgb", false);
        menuRemoveBox = GetBool("menuRemoveBox", false);
        ChanceofDeath = GetInt("ChanceofDeath", 0);
        MMPuLRGUI.mmpulverHue = (byte)GetInt("mmpulverHue", 100); MMPuLRGUI.mmpulverHueLast = MMPuLRGUI.mmpulverHue;
        disabledChatWinText = GetBool("disabledChatWinText", false);
        AllowColorCommand = GetBool("AllowColorCommand", false);
        AllowColorFortegreen = GetBool("AllowColorFortegreen", false);
        unlockmmpulverHue = GetBool("unlockmmpulverHue", false); if (MMPuLRGUI.mmpulverHue % 10 != 0 && MMPuLRGUI.mmpulverHue != 255) unlockmmpulverHue = true;
        MoreImpsMode = GetBool("MoreImpsMode", false);
        impcount = GetInt("impcount", 3);

        ChaosMode = GetBool("ChaosMode", false);
        ChaosInterval = GetFloat("ChaosInterval", 5f);

        SSPartyMode = GetBool("SSPartyMode", false);
        SSPartyEveryMode = GetBool("SSPartyEveryMode", false);
        SSPartySwapMode = GetBool("SSPartySwapMode", false);

        SameTasks = GetBool("SameTasks", false);
        MiniGameClone = GetBool("MiniGameClone", false);
        MiniGameCloneMaxFails = GetInt("MiniGameCloneMaxFails", 3);
        MiniGameSchool = GetBool("MiniGameSchool", false);
        MiniGameSchoolMaxFails = GetInt("MiniGameSchoolMaxFails", 3);

        ZombieSpawnImmediately = GetBool("ZombieSpawnImmediately", false);
        InfectionDistance = GetFloat("InfectionDistance", 1f);
        ZombieMatchDuration = GetFloat("ZombieMatchDuration", 60f);
        ZombieSpeedSetting = GetFloat("ZombieSpeedSetting", 1f);
        ZombieVisionSetting = GetFloat("ZombieVisionSetting", 1f);

        PotatoTransferDistance = GetFloat("PotatoTransferDistance", 1f);
        PotatoDetonationTime = GetFloat("PotatoDetonationTime", 15f);
        PotatoTransferCooldown = GetFloat("PotatoTransferCooldown", 1f);
        PotatoMatchDuration = GetFloat("PotatoMatchDuration", 120f);

        FreezeDistance = GetFloat("FreezeDistance", 1f);
        FreezeDeathTime = GetFloat("FreezeDeathTime", 10f);
        TaggerFreezeCooldown = GetFloat("TaggerFreezeCooldown", 1f);
        CrewUnfreezeCooldown = GetFloat("CrewUnfreezeCooldown", 1f);
        FreezeMatchDuration = GetFloat("FreezeMatchDuration", 120f);
        TaggerCount = GetInt("TaggerCount", 1);
        TaggerSpeedMod = GetFloat("TaggerSpeedMod", 1f);

        _trafficOnlyOne = GetBool("_trafficOnlyOne", false);
        TrafficGreenDuration = GetFloat("TrafficGreenDuration", 10f);
        TrafficYellowDuration = GetFloat("TrafficYellowDuration", 1f);
        TrafficRedDuration = GetFloat("TrafficRedDuration", 10f);
        TrafficMatchDuration = GetFloat("TrafficMatchDuration", 120f);

        teamFFA = GetBool("teamFFA", false);
        selectedTeamsFFA = (byte)GetInt("selectedTeamsFFA", 2);

        CopsCatchDistance = GetFloat("CopsCatchDistance", 1f);
        CopsCatchCooldownDuration = GetFloat("CopsCatchCooldownDuration", 1f);
        CopsCount = GetInt("CopsCount", 1);
        CopsMatchDuration = GetFloat("CopsMatchDuration", 120f);

        RoomRushTimer = Mathf.Clamp(GetFloat("RoomRushTimer", 20f), 10f, 45f);

        hitmanMatchDuration = GetFloat("hitmanMatchDuration", 120f);

        RulesTextClassic = GetString("RulesTextClassic", "Правила режима Классический:\n\nЧлены Экипажа должны вычислить и выкинуть с корабля всех Предателей путём голосования либо выполнить все задания. Предатели должны убить или выкинуть весь экипаж путём голосования. Предатели так же могут устроить саботаж и если Члены Экипажа не успеют вовремя починить то предталеи так же победят.");
        RulesTextClassicHnS = GetString("RulesTextClassicHnS", "Правила режима Прятки:\n\nМирные прячутца а предатели ищют.");
        RulesTextClassicChaos = GetString("RulesTextClassicChaos", "Правила под-режима Хаос:\n\nГлавные задачи Мирных и предателей такие же как и в классике, но каждые несколько секунд случайному живому игроку будет выдаваться случайная скорость/зрение/кд убийства.");
        RulesTextClassicSSParty = GetString("RulesTextClassicSSParty", "Правила под-режима Морф Вечеринка:\n\nГлавные задачи Мирных и предателей такие же как и в классике, но у всех игроков одинаковый облик, а если включен 'Свап' то все игроки меняются друг с другом обликами.");
        RulesTextMiniGameClone = GetString("RulesTextMiniGameClone", "Правила мини-игры Клон:\n\nЧлены Экипажа должны выполнить все свои задания и оставаться в живых. Предатели должны убить весь экипаж, предатель должен морфнуться в того игрока которого хочет убить, если предатель морфнулся в Игрока №1 а убил Игрока №2 то это будет считаться нарушением правил.");
        RulesTextMiniGameSchool = GetString("RulesTextMiniGameSchool", "Правила мини-игра Школа:\n\nЧлены Экипажа должны выполнить все свои задания и оставаться в живых. Предатели должны убить весь экипаж, предатель должен убивать только в коридорах.");
        RulesTextZombie = GetString("RulesTextZombie", "Правила режима Зомби:\n\nЦель Мирных (Голубых) выжить определенное количество секунд, цель Зобми (Зелёных) заразить всех Мирных. В начале игры Нулевой пациент (Предатель) заражается сразу/спустя 20 секунд, после этого он может заражать других игроков проходя рядом с ними. Заражённые игроки также могут заражать остальных.");
        RulesTextHotPotato = GetString("RulesTextHotPotato", "Правила режима Горячая Картошка:\n\nЦель Мирных (Голубых) выжить последним. В начале игры случайному игроку выдаётся картошка (Оранжевый). Игроки могут передавать картошку пройдя рядом, за 3 секунды до взрыва картошка становится чёрной, когда игрок взрывается и отправляется в призраки случайному человеку выдаётся картошка до тех пор пока не останется один игрок.");
        RulesTextFreezeTag = GetString("RulesTextFreezeTag", "Правила режима Заморозки:\n\nЦель Мирных (Лаймовых/Голубых) выжить определенное количество секунд, цель Таггеров (Красных) заморозить всех Мирных. Мирные могут размараживать замороженных игроков, чтобы разморозить или заморозить игрока нужно просто пройти рядом с ним, замороженные игроки не могут двигаться а так же если быть замороженным слишком долго то вы умрёте.");
        RulesTextTraffic = GetString("RulesTextTraffic", "Правила режима Светофор:\n\nЦель выполнить/выполнить-первым все задания. Когда ваш цвет лаймовый или жёлтый вы можете двигаться. Когда ваш цвет красный вам запрещено двигаться иначе вы умрёте. После выполнения всех заданий вы станете голубым.");
        RulesTextFFA = GetString("RulesTextFFA", "Правила режима Все Против Всех:\n\nНикаких правил тупо мочим друг друга, все игроки являются предателями, последний(яя) выживший(ая) игрок/команда побеждает.");
        RulesTextCNR = GetString("RulesTextCNR", "Правила режима Копы И Преступники:\n\nЦель Мирных (Черных/Желтых) выжить определенное количество секунд, цель Копов (Синих) поймать всех преступников. Чтобы поймать/освободить преступника нужно просто пройти рядом. Когда вас поймают вы тпхнитесь на случайный люк, станете желтым и не сможете двигаться до тех пор пока вас не освободят.");
        RulesTextRoomRush = GetString("RulesTextRoomRush", "Правила режима Забег На Скорость:\n\nЦель добраться до нужной комнаты как можно быстрее, если вы прибежите последним или не успеете то вы умрёте. Чтобы понять где нужная комната просто посмотрите где находится ваше единственное задание.");
        RulesTextHitman = GetString("RulesTextHitman", "Правила режима Хитман:\n\nУ каждого игрока есть цель (на вашем экране она красная). Убейте свою цель, чтобы получить её цель. Если убьёте не того — вы умрёте. Побеждает последний выживший, а если время вышло — все выжившие.");
    }

    public static void Load()
    {
        lock (LockObject)
        {
            string modDirectory = Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location);

            FolderPath = Path.GetFullPath(Path.Combine(modDirectory, "..", "config", "MMPuL Reforged"));

            FilePath = Path.Combine(FolderPath, "MMPuL Reforged.txt");

            if (!Directory.Exists(FolderPath))
                Directory.CreateDirectory(FolderPath);

            if (!File.Exists(FilePath))
                File.WriteAllText(FilePath, "");

            Data.Clear();

            string content = File.ReadAllText(FilePath);

            foreach (string entry in SplitEntries(content))
            {
                int separator = FindSeparator(entry);

                if (separator < 0)
                    continue;

                string key = entry[..separator].Trim();
                string value = entry[(separator + 1)..].Trim();

                if (key.Length == 0)
                    continue;

                Data[key] = value;
            }
        }
    }

    public static bool GetBool(string key, bool defaultValue = false)
    {
        lock (LockObject)
        {
            if (!Data.TryGetValue(key, out string value))
                return defaultValue;

            if (bool.TryParse(value, out bool result))
                return result;

            return defaultValue;
        }
    }

    public static int GetInt(string key, int defaultValue = 0)
    {
        lock (LockObject)
        {
            if (!Data.TryGetValue(key, out string value))
                return defaultValue;

            if (int.TryParse(value, NumberStyles.Integer,
                CultureInfo.InvariantCulture, out int result))
                return result;

            return defaultValue;
        }
    }

    public static float GetFloat(string key, float defaultValue = 0f)
    {
        lock (LockObject)
        {
            if (!Data.TryGetValue(key, out string value))
                return defaultValue;

            if (float.TryParse(value, NumberStyles.Float,
                CultureInfo.InvariantCulture, out float result))
                return result;

            return defaultValue;
        }
    }

    public static string GetString(string key, string defaultValue = "")
    {
        lock (LockObject)
        {
            if (!Data.TryGetValue(key, out string value))
                return defaultValue;

            return DecodeString(value);
        }
    }


    public static void SetBool(string key, bool value)
    {
        SetValue(key, value.ToString().ToLowerInvariant());
    }

    public static void SetInt(string key, int value)
    {
        SetValue(key, value.ToString(CultureInfo.InvariantCulture));
    }

    public static void SetFloat(string key, float value)
    {
        SetValue(key, value.ToString("R", CultureInfo.InvariantCulture));
    }

    public static void SetString(string key, string value)
    {
        SetValue(key, EncodeString(value ?? ""));
    }

    public static void Remove(string key)
    {
        lock (LockObject)
        {
            Data.Remove(key);
        }
    }

    public static void Save()
    {
        lock (LockObject)
        {
            StringBuilder builder = new StringBuilder();

            foreach (var pair in Data)
            {
                builder.Append(pair.Key);
                builder.Append('=');
                builder.Append(pair.Value);
                builder.Append(';');
                builder.AppendLine();
            }

            File.WriteAllText(FilePath, builder.ToString(), Encoding.UTF8);
        }
    }

    private static void SetValue(string key, string value)
    {
        if (string.IsNullOrWhiteSpace(key))
            throw new ArgumentException("Config key cannot be empty.");

        lock (LockObject)
        {
            Data[key] = value;
        }
    }

    private static string EncodeString(string value)
    {
        return "\"" + value
            .Replace("\\", "\\\\")
            .Replace("\"", "\\\"")
            .Replace(";", "\\;")
            .Replace("=", "\\=") + "\"";
    }

    private static string DecodeString(string value)
    {
        if (value.Length < 2 || value[0] != '"' ||
            value[^1] != '"')
            return value;

        StringBuilder result = new();
        bool escaped = false;

        for (int i = 1; i < value.Length - 1; i++)
        {
            char c = value[i];

            if (escaped)
            {
                result.Append(c);
                escaped = false;
            }
            else if (c == '\\')
            {
                escaped = true;
            }
            else
            {
                result.Append(c);
            }
        }

        if (escaped)
            result.Append('\\');

        return result.ToString();
    }

    private static List<string> SplitEntries(string content)
    {
        List<string> entries = new();
        StringBuilder current = new();

        bool inQuotes = false;
        bool escaped = false;

        foreach (char c in content)
        {
            if (escaped)
            {
                current.Append(c);
                escaped = false;
                continue;
            }

            if (c == '\\')
            {
                current.Append(c);
                escaped = true;
                continue;
            }

            if (c == '"')
                inQuotes = !inQuotes;

            if (c == ';' && !inQuotes)
            {
                entries.Add(current.ToString());
                current.Clear();
            }
            else
            {
                current.Append(c);
            }
        }

        if (current.Length > 0)
            entries.Add(current.ToString());

        return entries;
    }

    private static int FindSeparator(string entry)
    {
        bool inQuotes = false;
        bool escaped = false;

        for (int i = 0; i < entry.Length; i++)
        {
            char c = entry[i];

            if (escaped)
            {
                escaped = false;
                continue;
            }

            if (c == '\\')
            {
                escaped = true;
                continue;
            }

            if (c == '"')
                inQuotes = !inQuotes;

            if (c == '=' && !inQuotes)
                return i;
        }

        return -1;
    }
}

