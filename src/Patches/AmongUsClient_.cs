using HarmonyLib;
using InnerNet;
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
        if (NeedToSnapHost)
        {
            HostSnapTimer += Time.deltaTime;

            if (HostSnapTimer >= 0.15f)
            {
                PlayerControl.LocalPlayer?.NetTransform.RpcSnapTo(HostTargetSnapPosition);

                NeedToSnapHost = false;
                HostSnapTimer = 0f;
            }
        }


        if (AmongUsClient.Instance.AmHost && GameData.Instance != null)
        {
            bool isGameStarted = AmongUsClient.Instance.GameState == AmongUsClient.GameStates.Started;

            if (isGameStarted)
            {
                if (GameModeTab == 3)
                {
                    UpdateZombieMode();
                }
                else if (GameModeTab == 2)
                {
                    UpdateMiniGamesMode();
                }
                else if (GameModeTab == 4)
                {
                    UpdateHotPotatoMode();
                }
                else if (GameModeTab == 5)
                {
                    UpdateFreezeTagMode();
                }
                else if (GameModeTab == 6)
                {
                    UpdateTrafficLightMode();
                }
                else if (GameModeTab == 8)
                {
                    UpdateCopsAndRobbersMode();
                }
            }
            else
            {
                savedTasks = null;
                IsSSPartySwapActive = false;
                IsSSPartyActive = false;
                IsChaosActive = false;
                _zombieGameActive = false;
                _patientZeroSpawned = false;
                _zombieTimer = 0f;
                _zombieMatchTimer = 0f;

                _miniGamesApplied = false;
                _miniGamesTimer = 0f;
                MiniGameCloneActive = false;
                MiniGameCloneFails.Clear();
                MiniGameSchoolActive = false;
                MiniGameSchoolFails.Clear();

                _potatoGameActive = false;
                _firstPotatoSpawned = false;
                _potatoGlobalTimer = 0f;
                _potatoSpawnTimer = 0f;
                _potatoDetonationTimer = 0f;
                _potatoCooldownTimer = 0f;
                _playerWithPotatoId = 255;

                _freezeTagGameActive = false;
                _freezeTagGlobalTimer = 0f;
                _freezeTagStarted = false;
                FrozenTimers.Clear();
                PlayerCooldowns.Clear();
                TaggerIds.Clear();

                _trafficGameActive = false;
                _trafficStateTimer = 0f;
                _trafficRedGraceTimer = 0f;
                _trafficGraceActive = false;
                _trafficGlobalTimer = 0f;
                TrafficRedPositions.Clear();
                TrafficCompletedPlayers.Clear();

                IsFFAActive = false;

                _copsGameActive = false;
                _copsTeleported = false;
                _copsReady = false;
                _copsGlobalTimer = 0f;
                IsInJail.Clear();
                _copCatchCooldowns.Clear();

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