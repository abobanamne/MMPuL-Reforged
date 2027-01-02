

using AmongUs.GameOptions;
using mmpul.src.Utils;
using System.Collections.Generic;
using UnityEngine;
using static mmpul.src.Utils.Helpers;

namespace mmpul.src.Modes;

public static class CopsNRobbersMode
{

    public static bool _copsGameActive = false;
    public static bool _copsTeleported = false;
    public static bool _copsReady = false;
    public static float _copsGlobalTimer = 0f;
    public static readonly Dictionary<byte, bool> IsInJail = new();
    public static readonly Dictionary<int, float> _copCatchCooldowns = new();


    public static void UpdateCopsAndRobbersMode()
    {
        if (!_copsGameActive) return;
        bool allJailed = true;
        bool anyRobberFree = false;
        bool allTasksDone = true;

        var players = GameData.Instance.AllPlayers;
        _copsGlobalTimer += Time.deltaTime;

        if (_copsGlobalTimer >= States.CopsMatchDuration)
        {
            _copsGameActive = false;
            CoroutineManager.Instance.CoEndGameStart(false, GM.CNR);
            Debug.Log("[MMPuL Reforged] Time is out.");
            return;
        }
        if (_copsGlobalTimer >= 10f && !_copsTeleported)
        {
            _copsTeleported = true;

            foreach (var p in GameData.Instance.AllPlayers)
            {
                if (p == null || p.Object == null || p.Disconnected) continue;

                if (p.IsDead || p.RoleType == RoleTypes.CrewmateGhost) continue;

                PlayerControl pc = p.Object;
                int color = GetPlayerColor(pc);

                if (color == 1)
                {
                    int mapId = GameManager.Instance.LogicOptions.MapId;
                    int maxVents = mapId switch 
                    { 
                        0 => 13, 
                        1 => 11, 
                        2 => 11, 
                        3 => 13, 
                        4 => 11, 
                        5 => 9, 
                        _ => 11 
                    };
                    int ventId = Random.Range(0, maxVents);

                    pc.MyPhysics.RpcBootFromVent(ventId);
                }
            }
        }
        if (_copsGlobalTimer >= 11f && !_copsReady)
        {
            _copsReady = true;
        }

        bool HasCompletedTasks(PlayerControl p)
        {
            if (p.Data.Tasks == null || p.Data.Tasks.Count == 0) return false;

            return p.AllTasksCompleted();
        }

        foreach (var p in GameData.Instance.AllPlayers)
        {
            if (p == null || p.Object == null || p.Disconnected) continue;

            if (p.IsDead || p.RoleType == RoleTypes.CrewmateGhost) continue;

            PlayerControl pc = p.Object;
            int color = GetPlayerColor(pc);

            if (color == 6) 
            {
                allJailed = false;
                anyRobberFree = true;

                if (!HasCompletedTasks(pc))
                {
                    allTasksDone = false;
                }
            }
        }

        if (allTasksDone && anyRobberFree)
        {
            _copsGameActive = false;
            CoroutineManager.Instance.CoEndGameStart(false, GM.CNR);
            Debug.Log("[MMPuL Reforged] All tasks completed");
            return;
        }
        if (allJailed && players.Count > 1)
        {
            _copsGameActive = false;
            CoroutineManager.Instance.CoEndGameStart(true, GM.CNR);
            Debug.Log("[MMPuL Reforged] Everyone was catched");
            return;
        }

        foreach (var p1 in players)
        {
            if (!_copsReady) continue;
            if (p1 == null || p1.Object == null || p1.IsDead) continue;
            int color1 = GetPlayerColor(p1.Object);

            foreach (var p2 in players)
            {
                if (p1 == p2 || p2 == null || p2.Object == null || p2.IsDead) continue;
                int color2 = GetPlayerColor(p2.Object);

                if (color1 == 1 && color2 == 6)
                {
                    if (IsInRange(p1.Object, p2.Object, States.CopsCatchDistance))
                    {
                        float currentTime = Time.time;

                        if (_copCatchCooldowns.TryGetValue(p1.PlayerId, out float lastCatchTime))
                        {
                            if (currentTime - lastCatchTime >= States.CopsCatchCooldownDuration)
                            {
                                JailPlayer(p2.Object);
                                _copCatchCooldowns[p1.PlayerId] = currentTime;
                            }
                        }
                    }
                }
                else if (color1 == 6 && color2 == 5)
                {
                    if (IsInRange(p1.Object, p2.Object, 0.5f))
                    {
                        UnjailPlayer(p2.Object); 
                    }
                }
            }
        }
    }
    public static void JailPlayer(PlayerControl p)
    {
        if (IsInJail.ContainsKey(p.PlayerId) && IsInJail[p.PlayerId]) return;

        IsInJail[p.PlayerId] = true;
        SetPlayerColorSecure(p, 5);

        int mapId = GameManager.Instance.LogicOptions.MapId;
        int maxVents = mapId switch 
        { 
            0 => 13, 
            1 => 11, 
            2 => 11, 
            3 => 13, 
            4 => 11, 
            5 => 9, 
            _ => 11 
        };
        int ventId = Random.Range(0, maxVents);

        p.MyPhysics.RpcBootFromVent(ventId);
        CoroutineManager.Instance.CoVentDesyncFixStart(p, ventId);
    }

    public static void UnjailPlayer(PlayerControl p)
    {
        if (!IsInJail.ContainsKey(p.PlayerId) || !IsInJail[p.PlayerId]) return;

        IsInJail[p.PlayerId] = false;
        SetPlayerColorSecure(p, 6);
    }
}
