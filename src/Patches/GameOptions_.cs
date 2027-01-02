using HarmonyLib;
using UnityEngine;


namespace mmpul.src.Patches;

[HarmonyPatch(typeof(IGameOptionsExtensions), nameof(IGameOptionsExtensions.GetAdjustedNumImpostors))]
public static class GetAdjustedNumImpostorsPatch
{
    public static void Postfix(ref int __result)
    {
        if (Utils.States.GameModeTab == 1 && Utils.States.MoreImpsMode)
            __result = Utils.States.impcount;
    }
}
[HarmonyPatch(typeof(NumberOption), nameof(NumberOption.Increase))]
public static class IncreasePatch
{
    public static bool Prefix(NumberOption __instance)
    {

        if (!Input.GetKey(KeyCode.LeftShift) && !Input.GetKey(KeyCode.RightShift) && !Input.GetKey(KeyCode.LeftControl) && !Input.GetKey(KeyCode.RightControl)) return true;
        float step = 0.05f;
        if (__instance.Increment >= 1f && __instance.Title != StringNames.GameKillCooldown) step = 1f;
        __instance.Value += step;
        __instance.Value = Mathf.Min(__instance.Value, __instance.ValidRange.max);
        if (__instance.Value == 0.05f && __instance.Title == StringNames.GameKillCooldown) __instance.Value = 2.50f;
        __instance.UpdateValue();
        __instance.OnValueChanged.Invoke(__instance);
        __instance.AdjustButtonsActiveState();
        return false;
    }
}
[HarmonyPatch(typeof(NumberOption), nameof(NumberOption.Decrease))]
public static class DecreasePatch
{
    public static bool Prefix(NumberOption __instance)
    {

        if (!Input.GetKey(KeyCode.LeftShift) && !Input.GetKey(KeyCode.RightShift) && !Input.GetKey(KeyCode.LeftControl) && !Input.GetKey(KeyCode.RightControl)) return true;
        float step = 0.05f;
        if (__instance.Increment >= 1f && __instance.Title != StringNames.GameKillCooldown) step = 1f;
        __instance.Value -= step;
        __instance.Value = Mathf.Max(__instance.Value, __instance.ValidRange.min);

        __instance.UpdateValue();
        __instance.OnValueChanged.Invoke(__instance);
        __instance.AdjustButtonsActiveState();
        return false;
    }
}
[HarmonyPatch(typeof(NumberOption), nameof(NumberOption.Initialize))]
public static class InitializePatch
{
    public static void Postfix(NumberOption __instance)
    {
        if (__instance.Title == StringNames.GameKillCooldown) __instance.ValidRange = new FloatRange(0.05f, __instance.ValidRange.max);

        if (__instance.Title == StringNames.ViperDissolveTime || __instance.Title == StringNames.ScientistCooldown || 
            __instance.Title == StringNames.ScientistBatteryCharge ||
            __instance.Title == StringNames.PhantomDuration) 
                __instance.ValidRange = new(1f, __instance.ValidRange.max);

        if (__instance.Title == StringNames.GuardianAngelCooldown || __instance.Title == StringNames.EngineerCooldown || __instance.Title == StringNames.PhantomCooldown ||
            __instance.Title == StringNames.ShapeshifterCooldown || __instance.Title == StringNames.TrackerCooldown || __instance.Title == StringNames.TrackerDuration) 
                __instance.ValidRange = new(0f, __instance.ValidRange.max);

        if (__instance.Title == StringNames.GuardianAngelDuration)
                __instance.ValidRange = new(1f, 60f);

        if (__instance.Title == StringNames.MaxVentUses ||__instance.Title == StringNames.MaxTimeInVent)
                __instance.ValidRange = new(0f, 50f);

        if (__instance.Title == StringNames.EscapeTime || __instance.Title == StringNames.FinalEscapeTime) 
                __instance.ValidRange = new(0f, 300f);

        __instance.AdjustButtonsActiveState();
    }
}
