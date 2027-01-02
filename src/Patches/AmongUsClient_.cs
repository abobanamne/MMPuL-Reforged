using HarmonyLib;
using InnerNet;
using mmpul.src.Modes;
using mmpul.src.Utils;
using UnityEngine;
using static mmpul.src.MultiModePlugin;
using static mmpul.src.Utils.Helpers;
using static mmpul.src.Utils.States;

namespace mmpul.src.Patches;

[HarmonyPatch(typeof(AmongUsClient), nameof(AmongUsClient.Update))]
public static class UpdatePatch
{
    public static void Postfix()
    {
        if (HotPotatoMode.NeedToSnapHost)
        {
            HotPotatoMode.HostSnapTimer += Time.deltaTime;

            if (HotPotatoMode.HostSnapTimer >= 0.15f)
            {
                PlayerControl.LocalPlayer?.NetTransform.RpcSnapTo(HotPotatoMode.HostTargetSnapPosition);

                HotPotatoMode.NeedToSnapHost = false;
                HotPotatoMode.HostSnapTimer = 0f;
            }
        }


        if (AmongUsClient.Instance.AmHost && GameData.Instance != null)
        {
            bool isGameStarted = AmongUsClient.Instance.GameState == AmongUsClient.GameStates.Started;

            if (isGameStarted)
            {
                if (GameModeTab == 3)
                {
                    ZombieMode.UpdateZombieMode();
                }
                else if (GameModeTab == 2)
                {
                    MiniGames.UpdateMiniGamesMode();
                }
                else if (GameModeTab == 4)
                {
                    HotPotatoMode.UpdateHotPotatoMode();
                }
                else if (GameModeTab == 5)
                {
                    FreezeTagMode.UpdateFreezeTagMode();
                }
                else if (GameModeTab == 6)
                {
                    TrafficLightMode.UpdateTrafficLightMode();
                }
                else if (GameModeTab == 8)
                {
                    CopsNRobbersMode.UpdateCopsAndRobbersMode();
                }
            }
            else
            {
                savedTasks = null;
                IsSSPartySwapActive = false;
                IsSSPartyActive = false;
                IsChaosActive = false;
                ZombieMode._zombieGameActive = false;
                ZombieMode._patientZeroSpawned = false;
                ZombieMode._zombieTimer = 0f;
                ZombieMode._zombieMatchTimer = 0f;

                MiniGames._miniGamesApplied = false;
                MiniGames._miniGamesTimer = 0f;
                MiniGames.MiniGameCloneActive = false;
                MiniGames.MiniGameCloneFails.Clear();
                MiniGames.MiniGameSchoolActive = false;
                MiniGames.MiniGameSchoolFails.Clear();

                HotPotatoMode._potatoGameActive = false;
                HotPotatoMode._firstPotatoSpawned = false;
                HotPotatoMode._potatoGlobalTimer = 0f;
                HotPotatoMode._potatoSpawnTimer = 0f;
                HotPotatoMode._potatoDetonationTimer = 0f;
                HotPotatoMode._potatoCooldownTimer = 0f;
                HotPotatoMode._playerWithPotatoId = 255;

                FreezeTagMode._freezeTagGameActive = false;
                FreezeTagMode._freezeTagGlobalTimer = 0f;
                FreezeTagMode._freezeTagStarted = false;
                FreezeTagMode.FrozenTimers.Clear();
                FreezeTagMode.PlayerCooldowns.Clear();
                FreezeTagMode.TaggerIds.Clear();

                TrafficLightMode._trafficGameActive = false;
                TrafficLightMode._trafficStateTimer = 0f;
                TrafficLightMode._trafficRedGraceTimer = 0f;
                TrafficLightMode._trafficGraceActive = false;
                TrafficLightMode._trafficGlobalTimer = 0f;
                TrafficLightMode.TrafficRedPositions.Clear();
                TrafficLightMode.TrafficCompletedPlayers.Clear();

                IsFFAActive = false;

                CopsNRobbersMode._copsGameActive = false;
                CopsNRobbersMode._copsTeleported = false;
                CopsNRobbersMode._copsReady = false;
                CopsNRobbersMode._copsGlobalTimer = 0f;
                CopsNRobbersMode.IsInJail.Clear();
                CopsNRobbersMode._copCatchCooldowns.Clear();

                RoomRushActive = false;

                hitmanGameActive = false;
                hitmanTargets.Clear();

                TrackedColors.Clear();
            }
        }


        if (NeedToResetLobby && ShipStatus.Instance == null) ResetTimer += Time.deltaTime;

        if (ResetTimer >= 3.0f)
        {
            NeedToResetLobby = false;
            ResetTimer = 0f;

            if (endfromgame)
            {
                endfromgame = false;
                CustomNetworkHelper.ResetAllPlayersToLobbySettings();

                if (ChatWinText != "" && !disabledChatWinText) SendChatText(ChatWinText, false);
                ChatWinText = "";
            }
        }
    }

    [HarmonyPatch(typeof(AmongUsClient), nameof(AmongUsClient.OnGameEnd))]
    public static class OnGameEndPatch
    {
        public static void Postfix()
        {
            endfromgame = true;
        }
    }
    [HarmonyPatch(typeof(GameManager), nameof(GameManager.RpcEndGame))]
    public static class GameManagerRpcEndGamePatch
    {
        public static void Prefix(GameOverReason endReason)
        {
            if (GameModeTab == 1 || GameModeTab == 2)
            {
                bool w = true; bool d = false;
                if (GameManager.Instance.DidHumansWin(endReason)) w = false;
                if (endReason == GameOverReason.ImpostorDisconnect) d = true;
                string impsWithKills = "";
                foreach (var kv in ClassicImpLines)
                    impsWithKills += $"\t{kv.Value}{KillsSuffix(kv.Key)}\n";
                if (impsWithKills == "") impsWithKills = ImpsStr;
                BuildChatWinText(impsWithKills, CrewStr, GM.Classic, w, d);
            }
        }
    }
    [HarmonyPatch(typeof(AmongUsClient), nameof(AmongUsClient.OnDisconnected))]
    public static class OnDisconnectedPatch
    {
        public static void Postfix()
        {
            endfromgame = false;
        }
    }
    [HarmonyPatch(typeof(AmongUsClient), nameof(AmongUsClient.OnGameJoined))]
    public static class OnGameJoinedPatch
    {
        public static void Postfix()
        {
            playerVersions.Clear();

            CustomNetworkHelper.RpcVersion();
        }
    }
    [HarmonyPatch(typeof(AmongUsClient), nameof(AmongUsClient.OnPlayerLeft))]
    public static class OnPlayerLeftPatch
    {
        public static void Postfix(ClientData data, DisconnectReasons reason)
        {
            playerVersions.Remove(data?.Character?.PlayerId ?? byte.MaxValue);

            if (GameModeTab == 10 && hitmanGameActive && data.Character != null && AmongUsClient.Instance.AmHost)
            {
                HitmanRemovePlayer(data.Character.PlayerId);
            }
        }
    }
}