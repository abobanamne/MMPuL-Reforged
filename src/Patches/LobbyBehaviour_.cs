
using HarmonyLib;

namespace mmpul.src.Patches;

[HarmonyPatch(typeof(LobbyBehaviour), nameof(LobbyBehaviour.Start))]
public static class LobbyStartResetPatch
{
    [HarmonyPostfix]
    public static void Postfix()
    {
        if (AmongUsClient.Instance != null && AmongUsClient.Instance.AmHost)
        {
            MultiModePlugin.NeedToResetLobby = true;
            MultiModePlugin.ResetTimer = 0f;
            MultiModePlugin.nextSendTime = 15f;
        }
    }
}
