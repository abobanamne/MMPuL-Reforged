using HarmonyLib;
using mmpul.src.Utils;
using System;
using static mmpul.src.Utils.Helpers;

namespace mmpul.src.Patches;

[HarmonyPatch(typeof(ChatController), nameof(ChatController.AddChat))]
public static class AddChatPatch
{
    public static void Prefix(PlayerControl sourcePlayer, string chatText)
    {
        if (!AmongUsClient.Instance.AmHost) return;
        if (string.IsNullOrWhiteSpace(chatText)) return;

        string[] args = chatText.Split(' ', StringSplitOptions.RemoveEmptyEntries);

        if (args.Length == 0) return;

        switch (args[0].ToLowerInvariant())
        {
            case ".цвет":
            case ".ц":
            case ".colour":
            case ".color":
            case ".c":
            case "/цвет":
            case "/ц":
            case "/colour":
            case "/color":
            case "/c":
                if (args.Length < 2) return;
                if (!LobbyBehaviour.Instance) return;
                if (!ColorHelper.TryGetColor(args[1], out byte colorId)) return;
                if (!States.AllowColorCommand && sourcePlayer != PlayerControl.LocalPlayer) return;
                if (!States.AllowColorFortegreen && colorId == 18 && sourcePlayer != PlayerControl.LocalPlayer) return;
                sourcePlayer.RpcSetColor(colorId);
                UnityEngine.Debug.Log($"[MMPuL Reforged] {sourcePlayer.Data.PlayerName} gets color {colorId}");
                break;
        }
    }
}
[HarmonyPatch(typeof(ChatController), nameof(ChatController.SendChat))]
public static class ChatCommand
{
    public static bool Prefix(ChatController __instance)
    {
        string text = __instance.freeChatField.textArea.text;

        string[] args = text.Split(' ', StringSplitOptions.RemoveEmptyEntries);

        if (args.Length == 0) return true;

        switch (args[0].ToLowerInvariant())
        {
            case ".помощь":
            case ".хелп":
            case ".help":
            case "/помощь":
            case "/хелп":
            case "/help":
                __instance.freeChatField.textArea.Clear();
                __instance.timeSinceLastMessage = 0f;
                __instance.AddChat(PlayerControl.LocalPlayer, "<size=2.5><#F00>ЭТО СООБЩЕНИЕ ВИДИТЕ ТОЛЬКО ВЫ</size>\n\n<#A63BFF>/help - список всех команд (команда доступна только вам)\n\n/color {цвет} - окрасит вас в выбранный цвет");
                return false;
        }
        return true;
    }
}