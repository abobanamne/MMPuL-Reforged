using AmongUs.GameOptions;
using HarmonyLib;
using mmpul.src.Utils;
using UnityEngine;
using static mmpul.src.MultiModePlugin;

namespace mmpul.src.Patches;

[HarmonyPatch(typeof(PlayerPhysics), nameof(PlayerPhysics.LateUpdate))]
public static class LateUpdatePatch
{
    public static void Postfix(PlayerPhysics __instance)
    {
        if (!AmongUsClient.Instance.IsGameStarted)
        {
            if (playerVersions.TryGetValue(__instance.myPlayer.PlayerId, out uint v))
            {
                var (hue, major, minor, patch) = UnpackVersion(v);
                if (major == States.mmpulverX && minor == States.mmpulverY && patch == States.mmpulverZ) __instance.myPlayer.cosmetics.SetName($"<size=70%><color=#{Helpers.HueToHex(hue)}>MMPuL {major}.{minor}.{patch}</color></size>\n{__instance.myPlayer.Data.PlayerName}");
                else __instance.myPlayer.cosmetics.SetName($"<size=70%>*<color=#{Helpers.HueToHex(hue)}>MMPuL {major}.{minor}.{patch}</color></size>\n{__instance.myPlayer.Data.PlayerName}");
                __instance.myPlayer.cosmetics.nameText.transform.localPosition = new Vector3(0f, 0.093f, 0f);
            }
        }
    }
}
[HarmonyPatch(typeof(PlayerPhysics), nameof(PlayerPhysics.ClimbLadder))]
public class ClimbLadderPatch
{
    static void Prefix(PlayerPhysics __instance)
    {
        if (!AmongUsClient.Instance.AmHost)
            return;

        PlayerControl player = __instance.myPlayer;

        if (player == null)
            return;
        if (!States.NoImpLadderDChance && player.Data.Role.IsImpostor) return;
        if (Random.value < States.ChanceofDeath / 100f)
        {
            Debug.Log($"[MMPuL Reforged] {player.Data.PlayerName} died by falling from ladder");
            player.RpcSetRole(RoleTypes.CrewmateGhost, true);
        }
    }
}