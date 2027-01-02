using AmongUs.GameOptions;
using mmpul.src.Utils;
using UnityEngine;
using static mmpul.src.Utils.Helpers;
using static mmpul.src.Utils.States;

namespace mmpul.src.Modes;

public static class ZombieMode
{

    public static bool _zombieGameActive = false;
    public static float _zombieMatchTimer = 0f;
    public static float _zombieTimer = 0f;
    public static bool _patientZeroSpawned = false;

    public static void UpdateZombieMode()
    {
        if (!_zombieGameActive || !GameManager.Instance || !GameManager.Instance.GameHasStarted) return;

        if (_savedImpostorId != -1 && !_patientZeroSpawned)
        {
            var savedPlayer = GameData.Instance.GetPlayerById((byte)_savedImpostorId);
            if (savedPlayer == null || savedPlayer.Disconnected || savedPlayer.Object == null)
            {
                _zombieGameActive = false;
                CoroutineManager.Instance.CoEndGameStart(false, GM.Zombie, 3f, true);
                return;
            }
        }

        if (!_patientZeroSpawned)
        {
            _zombieTimer += Time.deltaTime;
            byte mapId = GameManager.Instance.LogicOptions.MapId;
            bool SpawnImmediately = ZombieSpawnImmediately && mapId != 4;
            if (_zombieTimer >= 25f || SpawnImmediately)
            {
                if (_savedImpostorId != -1)
                {
                    var p = GameData.Instance.GetPlayerById((byte)_savedImpostorId);
                    if (p != null && p.Object != null)
                    {
                        if (ZombieSpawnImmediately)
                        {
                            switch (mapId)
                            {
                                case 0:
                                case 3: 
                                    p.Object.MyPhysics.RpcBootFromVent(9); 
                                    break;
                                case 1: 
                                    p.Object.MyPhysics.RpcBootFromVent(3); 
                                    break;
                                case 2: 
                                    p.Object.MyPhysics.RpcBootFromVent(5); 
                                    break;
                                case 5: 
                                    p.Object.MyPhysics.RpcBootFromVent(2); 
                                    break;
                            }
                        }
                        SetPlayerColorSecure(p.Object, 2);
                        _patientZeroSpawned = true;
                        Debug.Log($"[MMPuL Reforged] {p.PlayerName} became a zombie.");
                    }
                }
                else
                {
                    foreach (var p in GameData.Instance.AllPlayers)
                    {
                        if (p != null && p.Object != null && !p.IsDead)
                        {
                            p.Object.RpcSetRole(RoleTypes.Crewmate, true);
                            SetPlayerColorSecure(p.Object, 2);
                            _patientZeroSpawned = true;
                            break;
                        }
                    }
                }
            }
        }

        if (!_patientZeroSpawned) return;

        int livingZombiesCount = 0;
        foreach (var p in GameData.Instance.AllPlayers)
        {
            if (p != null && p.Object != null && !p.IsDead && !p.Disconnected)
            {
                if (GetPlayerColor(p.Object) == 2)
                {
                    livingZombiesCount++;
                }
            }
        }

        if (livingZombiesCount == 0)
        {
            _zombieGameActive = false;
            Debug.Log("[MMPuL Reforged] No zombies left in game.");
            CoroutineManager.Instance.CoEndGameStart(false, GM.Zombie, 3f, true);
            return;
        }

        _zombieMatchTimer += Time.deltaTime;

        if (_zombieMatchTimer >= ZombieMatchDuration)
        {
            _zombieGameActive = false;
            Debug.Log("[MMPuL Reforged] Time out for zombies");
            CoroutineManager.Instance.CoEndGameStart(false, GM.Zombie);
            return;
        }

        var players = GameData.Instance.AllPlayers;
        bool humansLeft = false;

        for (int i = 0; i < players.Count; i++)
        {
            var p1 = players[i];
            if (p1 == null || p1.Object == null || p1.IsDead) continue;

            int p1Color = GetPlayerColor(p1.Object);
            if (p1Color == 10) humansLeft = true; 

            for (int j = i + 1; j < players.Count; j++)
            {
                var p2 = players[j];
                if (p2 == null || p2.Object == null || p2.IsDead) continue;

                int p2Color = GetPlayerColor(p2.Object);

                if ((p1Color == 2 && p2Color == 10) || (p1Color == 10 && p2Color == 2))
                {
                    if (IsInRange(p1.Object, p2.Object, InfectionDistance))
                    {
                        if (p1Color == 10) SetPlayerColorSecure(p1.Object, 2);
                        if (p2Color == 10) SetPlayerColorSecure(p2.Object, 2);
                    }
                }
            }
        }

        if (!humansLeft && players.Count > 1)
        {
            _zombieGameActive = false;
            Debug.Log("[MMPuL Reforged] Zombies wins");
            CoroutineManager.Instance.CoEndGameStart(true, GM.Zombie);
            return;
        }
    }
}
