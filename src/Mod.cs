using BepInEx;
using BepInEx.Unity.IL2CPP;
using BepInEx.Configuration;
using UnityEngine;
using AmongUs.GameOptions;
using System;
using System.Collections.Generic;
using mmpul.src.Utils;
using static mmpul.src.Utils.CustomNetworkHelper;


namespace mmpul.src
{
    [BepInPlugin("MMPuL-reforged", "Multi Mode Public Lobby Reforged", mmpulver)]
    public class MultiModePlugin : BasePlugin
    {

		public const string mmpulver = "1.0.0"; 

		public static float nextSendTime = 0f;
		public static IGameOptions SavedLobbyOptionsBackup = null;
		public static bool NeedToResetLobby = false;
		public static float ResetTimer = 0f;
		public static bool endfromgame = false;
		public static string ChatWinText = "";
		public static string ImpsStr = "";
		public static string CrewStr = "";
		public static Dictionary<byte, int> KillCounts = new();
		public static List<KeyValuePair<byte, string>> ClassicImpLines = new();
		public static string KillsSuffix(byte id) {KillCounts.TryGetValue(id, out int k); return $"— убийства:{k}";}

		
		public static Dictionary<byte, uint> playerVersions = new();
		public static uint PackVersion(byte hue, byte major, byte minor, byte patch) => (uint)(hue | (major << 8) | (minor << 16) | (patch << 24));
		public static (byte hue, byte major, byte minor, byte patch) UnpackVersion(uint value) => ((byte)value,(byte)(value >> 8),(byte)(value >> 16),(byte)(value >> 24));
		
		public static byte[] savedTasks = null;
		

		public static bool IsFFAActive = false;
		
		public static bool teamFFA = false;
		public static byte selectedTeamsFFA = 2;
		public static Dictionary<byte, int> playerTeams = new();
		


		public static Dictionary<byte, byte> hitmanTargets = new();
		public static bool hitmanGameActive = false;
		public static int hitmanMatchId = 0;


		public static void HitmanRemovePlayer(byte removed)
		{
			byte hunter = 255;
			foreach (var kv in hitmanTargets)
			{
				if (kv.Value == removed && kv.Key != removed) { hunter = kv.Key; break; }
			}
			bool hasNext = hitmanTargets.TryGetValue(removed, out byte next);
			hitmanTargets.Remove(removed);
			if (hunter == 255) return;
			if (!hasNext || next == hunter)
			{
				hitmanTargets.Remove(hunter);
				return;
			}
			hitmanTargets[hunter] = next;
			var newRed = GameData.Instance.GetPlayerById(next);
			var Hunter = GameData.Instance.GetPlayerById(hunter);
			if (newRed != null && newRed.Object != null && Hunter != null)
			{
				BatchedMessage batch = new(Hunter.ClientId);
				batch.QueueSetColor(newRed.Object, 0);
				batch.FinishBatch();
			}
		}

		
        public static Dictionary<byte, int> TrackedColors = new();
		
		public static ConfigEntry<string> knopkaDlyaOtkritiyaMenuMMPuL;
		public static ConfigEntry<string> knopkaDlyaOtpravkiPravil;
		public static ConfigEntry<string> knopkaDlyaOtpravkiNastroek;

        public override void Load()
        {
			ConfigManager.Load();
            ConfigManager.LoadGameSettings();
            var harmony = new HarmonyLib.Harmony("MMPuL_Reforged");
            harmony.PatchAll();
            AddComponent<UI.MMPuLRGUI>();
			AddComponent<Utils.CoroutineManager>();

			
			knopkaDlyaOtkritiyaMenuMMPuL = Config.Bind("MMPuL Reforged",
                                "MenuKey",
                                "F3",
                                "Кнопка для открытия меню MMPuL Reforged.");
			knopkaDlyaOtpravkiPravil = Config.Bind("MMPuL Reforged",
                                "RulesKey",
                                "F1",
                                "Кнопка для отправки правил выбранного режима в чат.");
			knopkaDlyaOtpravkiNastroek = Config.Bind("MMPuL Reforged",
                                "SettingsKey",
                                "F2",
                                "Кнопка для отправки настроек выбранного режима в чат.");

			Application.quitting += (Action)ConfigManager.SaveGameSettings;

        }

    }
}