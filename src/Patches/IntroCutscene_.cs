using HarmonyLib;
using System;
using System.Collections.Generic;

using UnityEngine;

namespace mmpul.src.Patches;

internal class IntroCutscene_
{
    [HarmonyPatch(typeof(IntroCutscene), nameof(IntroCutscene.BeginCrewmate))]
    public static class BeginCrewmatePatch
    {
        public static void Postfix(IntroCutscene __instance) => IntroGameMode(__instance); 
    }
    [HarmonyPatch(typeof(IntroCutscene), nameof(IntroCutscene.BeginImpostor))]
    public static class BeginImpostorPatch
    {
        public static void Postfix(IntroCutscene __instance) => IntroGameMode(__instance); 
    }
    public static void IntroGameMode(IntroCutscene __instance)
    {
        var color = new Color(1f, 1f, 1f);
        switch (Utils.States.GameModeTab)
        {
            case 2:
                __instance.TeamTitle.text = "Мини-игры";
                color = new Color(1f, 0.4f, 0.4f);
                break;

            case 3:
                __instance.TeamTitle.text = "Зомби Режим";
                color = new Color(0f, 0.80f, 0f);
                break;

            case 4:
                __instance.TeamTitle.text = "<size=12>Горячая Картошка</size>";
                color = new Color(1f, 0.65f, 0f);
                break;

            case 5:
                __instance.TeamTitle.text = "Заморозки";
                color = new Color(0.65f, 1f, 1f);
                break;

            case 6:
                __instance.TeamTitle.text = "Светофор";
                color = new Color(0f, 1f, 0f);
                break;

            case 7:
                __instance.TeamTitle.text = "<size=10>FFA</size>";
                color = new Color(0f, 1f, 1f);
                break;

            case 8:
                __instance.TeamTitle.text = "<size=10>Копы и Преступники</size>";
                color = new Color(0f, 0f, 1f);
                break;

            case 9:
                __instance.TeamTitle.text = "<size=10>Забег На Скорость</size>";
                color = new Color(1f, 0.8f, 0.8f);
                break;

            case 10:
                __instance.TeamTitle.text = "Хитман";
                color = new Color(0.5f, 0.5f, 0.5f);
                break;

            default:
                return;
        }
        __instance.TeamTitle.color = color;
        __instance.BackgroundBar.material.SetColor("_Color", color);
        __instance.ImpostorText.text = "Multi Mode Public Lobby Reforged";
    }

}
