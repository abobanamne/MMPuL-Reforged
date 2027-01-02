using AmongUs.GameOptions;
using HarmonyLib;
using Hazel;
using mmpul.src.Modes;
using mmpul.src.Utils;
using static mmpul.src.MultiModePlugin;
using static mmpul.src.Utils.States;

namespace mmpul.src.Patches;

[HarmonyPatch(typeof(PlayerControl), nameof(PlayerControl.MurderPlayer))]
public static class MurderPlayerPatch
{
    public static void Postfix(PlayerControl __instance, PlayerControl target, MurderResultFlags resultFlags)
    {
        if ((GameModeTab == 1 || GameModeTab == 2 || GameModeTab == 7 || GameModeTab == 10) && __instance != null && target != null && (resultFlags & MurderResultFlags.Succeeded) != 0)
        {
            KillCounts.TryGetValue(__instance.PlayerId, out int kc);
            KillCounts[__instance.PlayerId] = kc + 1;
        }
        if (GameModeTab == 2)
        {
            if (MiniGames.MiniGameCloneActive)
            {
                if (__instance.shapeshiftTargetPlayerId != target.PlayerId)
                {
                    if (!MiniGames.MiniGameCloneFails.ContainsKey(__instance.PlayerId)) MiniGames.MiniGameCloneFails[__instance.PlayerId] = 0;
                    MiniGames.MiniGameCloneFails[__instance.PlayerId]++;
                    UnityEngine.Debug.Log($"[MMPuL Reforged] {__instance.Data.PlayerName} killed player while wasn't shifted to them");
                    if (MiniGames.MiniGameCloneFails[__instance.PlayerId] > MiniGameCloneMaxFails)
                    {
                        __instance.RpcSetRole(RoleTypes.ImpostorGhost, true);
                        UnityEngine.Debug.Log($"[MMPuL Reforged] {__instance.Data.PlayerName} became a ghost.");
                    }
                }
            }
            if (MiniGames.MiniGameSchoolActive)
            {
                bool isinroom = Utils.Helpers.IsPlayerInRoom(target);
                if (target == PlayerControl.LocalPlayer) isinroom = Utils.Helpers.HostRoom1SAgo();

                if (isinroom)
                {
                    if (!MiniGames.MiniGameSchoolFails.ContainsKey(__instance.PlayerId)) MiniGames.MiniGameSchoolFails[__instance.PlayerId] = 0;
                    MiniGames.MiniGameSchoolFails[__instance.PlayerId]++;
                    UnityEngine.Debug.Log($"[MMPuL Reforged] {__instance.Data.PlayerName} killed player in room.");
                    if (MiniGames.MiniGameSchoolFails[__instance.PlayerId] > MiniGameSchoolMaxFails)
                    {
                        __instance.RpcSetRole(RoleTypes.ImpostorGhost, true);
                        UnityEngine.Debug.Log($"[MMPuL Reforged] {__instance.Data.PlayerName} became a ghost.");
                    }
                }
            }
        }
        if (GameModeTab == 10 && hitmanGameActive && AmongUsClient.Instance.AmHost && target != null && (resultFlags & MurderResultFlags.Succeeded) != 0)
        {
            if (!hitmanTargets.TryGetValue(__instance.PlayerId, out byte currentTarget)) return;
            if (target.PlayerId == currentTarget)
            {
                HitmanRemovePlayer(target.PlayerId);
            }
            else
            {
                HitmanRemovePlayer(target.PlayerId);
                __instance.RpcSetRole(RoleTypes.CrewmateGhost, true);
                HitmanRemovePlayer(__instance.PlayerId);
            }
        }
    }
}
[HarmonyPatch(typeof(PlayerControl), nameof(PlayerControl.RpcMurderPlayer))]
public static class RpcMurderPlayerPatch
{
    public static bool Prefix()
    {
        if (ZombieMode._zombieGameActive) return false;
        return true;
    }
}
[HarmonyPatch(typeof(PlayerControl), nameof(PlayerControl.HandleRpc))]
public static class PlayerControlHandleRpcPatch
{
    public static void Postfix(PlayerControl __instance, byte callId, MessageReader reader)
    {
        switch (callId)
        {
            case 111:
                var r = reader.ReadMessage();
                if (r.Length > reader.Length || r.Length < reader.BytesRemaining) return;
                uint version = r.ReadUInt32();
                if (playerVersions.TryAdd(__instance.PlayerId, version))
                {
                    CustomNetworkHelper.RpcVersion();
                    if (AmongUsClient.Instance.AmHost) CustomNetworkHelper.RpcGM();
                }
                break;
        }
    }
}
[HarmonyPatch(typeof(PlayerControl), nameof(PlayerControl.ReportDeadBody))]
public static class DisableReportPatch
{
    public static bool Prefix()
    {
        if (SSPartyEveryMode)
        {
            if (IsSSPartyActive) { CoroutineManager.Instance.CoSSPartyStart(PlayerControl.AllPlayerControls[UnityEngine.Random.Range(0, PlayerControl.AllPlayerControls.Count)]); }
            if (IsSSPartySwapActive) { CoroutineManager.Instance.CoSSPartySwapStart(); }
        }
        else if (IsSSPartyActive || IsSSPartySwapActive)
        {
            CoroutineManager.Instance.CoSSPartyGhostBackStart();
        }
        if (MiniGames.MiniGameSchoolActive || MiniGames.MiniGameCloneActive 
            || GameModeTab == 3 || GameModeTab == 4 || GameModeTab == 5 || GameModeTab == 6 
            || GameModeTab == 7 || GameModeTab == 8 || GameModeTab == 9 || GameModeTab == 10)
        {
            return false;
        }
        return true;
    }
}
