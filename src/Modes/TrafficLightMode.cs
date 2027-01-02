

using AmongUs.GameOptions;
using mmpul.src.Utils;
using System.Collections.Generic;
using UnityEngine;
using static mmpul.src.Utils.Helpers;

namespace mmpul.src.Modes;

public static class TrafficLightMode
{
    public enum TrafficState 
    { 
        Green, 
        Yellow, 
        Red 
    }

    public static Dictionary<byte, Vector2> TrafficRedPositions = new();
    public static List<byte> TrafficCompletedPlayers = new();

    public static TrafficState CurrentTrafficState = TrafficState.Green;
    public static bool _trafficGameActive = false;
    public static float _trafficStateTimer = 0f;
    public static float _trafficGlobalTimer = 0f;
    public static float _trafficRedGraceTimer = 0f;
    public static bool IsRedLightActive = false;
    public static bool _trafficGraceActive = false;
    public static void UpdateTrafficLightMode()
    {
        if (!_trafficGameActive) return;
        if (HudManager.Instance.IsIntroDisplayed) return;
        _trafficStateTimer += Time.deltaTime;
        _trafficGlobalTimer += Time.deltaTime;
        if (_trafficGlobalTimer >= States.TrafficMatchDuration)
        {
            _trafficGameActive = false;
            Debug.Log("[MMPuL Reforged] Time out");
            CoroutineManager.Instance.CoEndGameStart(true, GM.Traffic);
            return;
        }
        if (CurrentTrafficState == TrafficState.Green)
        {
            if (_trafficStateTimer >= States.TrafficGreenDuration)
            {
                CurrentTrafficState = TrafficState.Yellow;
                _trafficStateTimer = 0f;

                foreach (var p in GameData.Instance.AllPlayers)
                {
                    if (p != null && p.Object != null && !p.IsDead && p.RoleType != RoleTypes.CrewmateGhost && !TrafficCompletedPlayers.Contains(p.PlayerId))
                    {
                        SetPlayerColorSecure(p.Object, 5);
                    }
                }
            }
        }
        else if (CurrentTrafficState == TrafficState.Yellow)
        {
            if (_trafficStateTimer >= States.TrafficYellowDuration)
            {
                CurrentTrafficState = TrafficState.Red;
                _trafficStateTimer = 0f;
                _trafficRedGraceTimer = 0f;
                _trafficGraceActive = true;
                TrafficRedPositions.Clear();

                foreach (var p in GameData.Instance.AllPlayers)
                {
                    if (p != null && p.Object != null && !p.IsDead && p.RoleType != RoleTypes.CrewmateGhost && !TrafficCompletedPlayers.Contains(p.PlayerId))
                    {
                        SetPlayerColorSecure(p.Object, 0);
                        TrafficRedPositions[p.PlayerId] = p.Object.transform.position;
                    }
                }
            }
        }
        else if (CurrentTrafficState == TrafficState.Red)
        {
            if (!IsRedLightActive)
            {
                _trafficRedGraceTimer += Time.deltaTime;

                if (_trafficRedGraceTimer >= States.TrafficRedDelay)
                {
                    IsRedLightActive = true;
                    TrafficRedPositions.Clear();

                    foreach (var p in GameData.Instance.AllPlayers)
                    {
                        if (p != null && p.Object != null && !p.IsDead && !TrafficCompletedPlayers.Contains(p.PlayerId))
                        {
                            TrafficRedPositions[p.PlayerId] = p.Object.transform.position;
                        }
                    }
                }
            }
            else
            {
                foreach (var p in GameData.Instance.AllPlayers)
                {
                    if (p == null || p.Object == null || p.IsDead || TrafficCompletedPlayers.Contains(p.PlayerId)) continue;

                    if (TrafficRedPositions.ContainsKey(p.PlayerId))
                    {
                        if (Vector2.Distance(TrafficRedPositions[p.PlayerId], p.Object.transform.position) > 1.0f)
                        {
                            p.Object.RpcSetRole(RoleTypes.CrewmateGhost, true);
                        }
                    }
                }
            }

            if (_trafficStateTimer >= States.TrafficRedDuration)
            {
                CurrentTrafficState = TrafficState.Green;
                _trafficStateTimer = 0f;
                IsRedLightActive = false; 
                _trafficRedGraceTimer = 0f;
                TrafficRedPositions.Clear();

                foreach (var p in GameData.Instance.AllPlayers)
                {
                    if (p != null && p.Object != null && !p.IsDead && !TrafficCompletedPlayers.Contains(p.PlayerId))
                    {
                        SetPlayerColorSecure(p.Object, 11);
                    }
                }
            }
        }

        int alivePlayersCount = 0;
        int completedPlayersCount = 0;

        foreach (var p in GameData.Instance.AllPlayers)
        {
            if (p == null || p.Object == null || p.Disconnected) continue;

            bool isGhost = p.IsDead || p.RoleType == RoleTypes.CrewmateGhost;
            if (isGhost) continue;

            alivePlayersCount++;
            bool HasCompletedTasks(PlayerControl p)
            {
                if (p.Data.Tasks == null || p.Data.Tasks.Count == 0) return false;

                return p.AllTasksCompleted();
            }
            bool isDone = HasCompletedTasks(p.Object);
            if (isDone)
            {
                completedPlayersCount++;
                if (!TrafficCompletedPlayers.Contains(p.PlayerId))
                {
                    TrafficCompletedPlayers.Add(p.PlayerId);
                    SetPlayerColorSecure(p.Object, 10);
                    Debug.Log($"[MMPuL Reforged] {p.PlayerName} did every task and now is safe.");
                    if (States._trafficOnlyOne)
                    {
                        _trafficGameActive = false;
                        Debug.Log($"[MMPuL Reforged] {p.PlayerName} won first.");
                        CoroutineManager.Instance.CoEndGameStart(true, GM.Traffic);
                        return;
                    }
                }
                continue;
            }

            if (CurrentTrafficState == TrafficState.Red && !_trafficGraceActive)
            {
                if (TrafficRedPositions.ContainsKey(p.PlayerId))
                {
                    Vector2 originalPos = TrafficRedPositions[p.PlayerId];
                    Vector2 currentPos = p.Object.transform.position;

                    if (Vector2.Distance(originalPos, currentPos) > 1.0f)
                    {
                        Debug.Log($"[MMPuL Reforged] Player {p.PlayerName} moved on Red Light");
                        p.Object.RpcSetRole(RoleTypes.CrewmateGhost, true);
                    }
                }
            }
        }

        if (alivePlayersCount == 0)
        {
            _trafficGameActive = false;
            CoroutineManager.Instance.CoEndGameStart(true, GM.Traffic);
        }
        else if (!States._trafficOnlyOne && completedPlayersCount == alivePlayersCount)
        {
            _trafficGameActive = false;
            CoroutineManager.Instance.CoEndGameStart(true, GM.Traffic);
        }
    }
}
