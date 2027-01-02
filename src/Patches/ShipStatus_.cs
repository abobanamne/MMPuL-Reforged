
using HarmonyLib;
using mmpul.src.Modes;
using mmpul.src.Utils;
using static mmpul.src.MultiModePlugin;
using static mmpul.src.Utils.States;

namespace mmpul.src.Patches;

[HarmonyPatch(typeof(ShipStatus), nameof(ShipStatus.Start))]
public static class GameStartForColorsPatch
{
    public static void Postfix()
    {
        if (!AmongUsClient.Instance.AmHost || GameData.Instance == null) return;
        Helpers.RecordPositionsRoutineStart(PlayerControl.LocalPlayer);
        if (GameManager.Instance != null && GameManager.Instance.LogicOptions != null)
        {
           SavedLobbyOptionsBackup = Utils.CustomNetworkHelper.CreateCloneOptions(GameManager.Instance.LogicOptions.currentGameOptions);
        }

        TrackedColors.Clear();
        if (GameModeTab == 1)
        {
            if (ChaosMode) { IsChaosActive = true; CoroutineManager.Instance.CoChaosModeStart(); }
            if (SSPartyMode)
            {
                if (!SSPartySwapMode)
                {
                    IsSSPartyActive = true;
                    if (selectedPlayer == 0)
                    {
                        var players = PlayerControl.AllPlayerControls;
                        TargetPlayer = players[UnityEngine.Random.Range(0, players.Count)];
                    }
                    else
                    {
                        TargetPlayer = PlayerControl.AllPlayerControls[selectedPlayer - 1];
                    }
                    CoroutineManager.Instance.CoSSPartyStart(TargetPlayer);
                }
                else
                {
                    IsSSPartySwapActive = true;
                    CoroutineManager.Instance.CoSSPartySwapStart();
                }
            }
        }
        else if (GameModeTab == 2)
        {
            MiniGames._miniGamesTimer = 0f;
            MiniGames._miniGamesApplied = false;
            if (MiniGameClone) MiniGames.MiniGameCloneActive = true;
            if (MiniGameSchool) MiniGames.MiniGameSchoolActive = true;
        }
        else if (GameModeTab == 3)
        {
            foreach (var p in GameData.Instance.AllPlayers)
            {
                if (p != null && p.Object != null) Helpers.SetPlayerColorSecure(p.Object, 10);
            }
            ZombieMode._zombieTimer = 0f;
            ZombieMode._patientZeroSpawned = false;
            ZombieMode._zombieGameActive = true;
        }
        else if (GameModeTab == 4)
        {
            foreach (var p in GameData.Instance.AllPlayers)
            {
                if (p != null && p.Object != null) Helpers.SetPlayerColorSecure(p.Object, 10);
            }
            HotPotatoMode._potatoGameActive = true;
            HotPotatoMode._firstPotatoSpawned = false;
            HotPotatoMode._potatoGlobalTimer = 0f;
            HotPotatoMode._potatoSpawnTimer = 0f;
            HotPotatoMode._playerWithPotatoId = 255;
        }
        else if (GameModeTab == 5)
        {
            foreach (var p in GameData.Instance.AllPlayers)
            {
                if (p != null && p.Object != null) Helpers.SetPlayerColorSecure(p.Object, 11);
            }

            FreezeTagMode._freezeTagGameActive = true;
            FreezeTagMode._freezeTagGlobalTimer = 0f;
            FreezeTagMode._freezeTagStarted = false;
            FreezeTagMode.FrozenTimers.Clear();
            FreezeTagMode.PlayerCooldowns.Clear();
            FreezeTagMode.TaggerIds.Clear();
        }
        else if (GameModeTab == 6)
        {
            foreach (var p in GameData.Instance.AllPlayers)
            {
                if (p != null && p.Object != null) Helpers.SetPlayerColorSecure(p.Object, 11);
            }
            TrafficLightMode._trafficGameActive = true;
            TrafficLightMode.CurrentTrafficState = TrafficLightMode.TrafficState.Green;
            TrafficLightMode._trafficStateTimer = 0f;
            TrafficLightMode._trafficGraceActive = false;
            TrafficLightMode.TrafficRedPositions.Clear();
            TrafficLightMode.TrafficCompletedPlayers.Clear();
        }
        else if (GameModeTab == 8)
        {
            CopsNRobbersMode.IsInJail.Clear();
            CopsNRobbersMode._copCatchCooldowns.Clear();
            CopsNRobbersMode._copsGlobalTimer = 0f;
            CopsNRobbersMode._copsGameActive = true;
            CopsNRobbersMode._copsTeleported = false;
            CopsNRobbersMode._copsReady = false;
            var players = PlayerControl.AllPlayerControls;

            System.Random random = new();

            for (int i = players.Count - 1; i > 0; i--)
            {
                int j = random.Next(i + 1);
                (players[i], players[j]) = (players[j], players[i]);
            }

            int copsCount = System.Math.Min(CopsCount, players.Count);

            for (int i = 0; i < players.Count; i++)
            {
                if (i < copsCount)
                {
                    Helpers.SetPlayerColorSecure(players[i], 1);
                }
                else
                {
                    CopsNRobbersMode.IsInJail[players[i].PlayerId] = false;
                    Helpers.SetPlayerColorSecure(players[i], 6);
                }
            }
        }
        else if (GameModeTab == 9)
        {
            CoroutineManager.Instance.CoRoomRushStart();
        }
        else if (GameModeTab == 10)
        {
            hitmanGameActive = true;
            hitmanMatchId++;
            CoroutineManager.Instance.CoHitmanStart();
        }
    }
}

[HarmonyPatch(typeof(ShipStatus), nameof(ShipStatus.CloseDoorsOfType))]
public static class DisableCloseDoors
{
    static bool Prefix()
    {
        if (GameModeTab != 1) return false; 
        if (MiniGames.MiniGameCloneActive || MiniGames.MiniGameSchoolActive) return false;
        return true;
    }
}
[HarmonyPatch(typeof(SabotageSystemType), nameof(SabotageSystemType.UpdateSystem))]
public static class DisableSabotages
{
    static bool Prefix()
    {
        if (GameModeTab != 1) return false; 
        if (MiniGames.MiniGameCloneActive || MiniGames.MiniGameSchoolActive) return false;
        return true;
    }
}