using HarmonyLib;
using mmpul.src.Modes;
using static mmpul.src.Utils.States;

namespace mmpul.src.Patches;


[HarmonyPatch(typeof(Vent), nameof(Vent.EnterVent))]
public static class EnterVentPatch
{
    static void Postfix(Vent __instance, PlayerControl pc)
    {
        if (pc.Data.Role.IsImpostor)
        {
            if (MiniGames.MiniGameCloneActive || MiniGames.MiniGameSchoolActive) pc.MyPhysics.RpcBootFromVent(__instance.Id);
        }
        if (GameModeTab != 1 && GameModeTab != 2)
        {
            pc.MyPhysics.RpcBootFromVent(__instance.Id);
        }
    }
}
