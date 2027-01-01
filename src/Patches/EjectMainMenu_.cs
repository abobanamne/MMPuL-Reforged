using HarmonyLib;

namespace mmpul.src.Patches;

[HarmonyPatch(typeof(EjectMainMenu), nameof(EjectMainMenu.EjectCrewmate))]
public static class EjectMainMenuEjectCrewmatePatch
{
    public static bool Prefix(EjectMainMenu __instance)
    {
        for (int i = 0; i < 50; i++)
        {
            PlayerParticle playerParticle = __instance.pool.Get<PlayerParticle>();
            PlayerMaterial.SetColors(UnityEngine.Random.Range(0, 17), playerParticle.myRend);
            __instance.PlacePlayer(playerParticle, false);
        }
        return false;
    }
}
