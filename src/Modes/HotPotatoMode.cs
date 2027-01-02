
using AmongUs.GameOptions;
using mmpul.src.Utils;
using System.Collections.Generic;
using UnityEngine;
using static mmpul.src.Utils.Helpers;
using static mmpul.src.Utils.States;

namespace mmpul.src.Modes;

public static class HotPotatoMode
{
    public static bool NeedToSnapHost = false;
    public static float HostSnapTimer = 0f;
    public static Vector2 HostTargetSnapPosition = Vector2.zero;
    public static float _potatoGlobalTimer = 0f;
    public static float _potatoSpawnTimer = 0f;
    public static float _potatoDetonationTimer = 0f;
    public static float _potatoCooldownTimer = 0f;
    public static byte _playerWithPotatoId = 255;
    public static bool _potatoGameActive = false;
    public static bool _firstPotatoSpawned = false;
    public static bool _potatoBlackWarningTriggered = false;


    public static void UpdateHotPotatoMode()
    {
        if (!_potatoGameActive) return;

        // 1. Таймер глобальной длительности игры
        _potatoGlobalTimer += Time.deltaTime;
        if (_potatoGlobalTimer >= PotatoMatchDuration)
        {
            _potatoGameActive = false;
            Debug.Log("[MMPuL Reforged] Time is out. Survived wins");
            CoroutineManager.Instance.CoEndGameStart(true, GM.HotPotato);
            return;
        }

        if (_potatoCooldownTimer > 0f) _potatoCooldownTimer -= Time.deltaTime;

        if (!_firstPotatoSpawned)
        {
            _potatoSpawnTimer += Time.deltaTime;
            if (_potatoSpawnTimer >= 10f)
            {
                List<PlayerControl> alivePlayers = new();
                foreach (var p in GameData.Instance.AllPlayers)
                {
                    if (p != null && !p.IsDead && p.Object != null) alivePlayers.Add(p.Object);
                }

                if (alivePlayers.Count > 0)
                {
                    int index = Random.Range(0, alivePlayers.Count);
                    PlayerControl target = alivePlayers[index];

                    _playerWithPotatoId = target.PlayerId;
                    _firstPotatoSpawned = true;
                    _potatoDetonationTimer = 0f;
                    _potatoBlackWarningTriggered = false;

                    SetPlayerColorSecure(target, 4);
                    Debug.Log($"[MMPuL Reforged] First potato given: {target.Data.PlayerName}");
                }
            }
            return;
        }

        var currentPotatoPlayer = GameData.Instance.GetPlayerById(_playerWithPotatoId)?.Object;

        if (currentPotatoPlayer == null || currentPotatoPlayer.Data == null || currentPotatoPlayer.Data.Disconnected)
        {
            Debug.Log("[MMPuL Reforged] Player with potato left, so new one wiould be given a potato");

            List<PlayerControl> remainingPlayers = new();
            foreach (var p in GameData.Instance.AllPlayers)
            {
                if (p != null && !p.IsDead && p.Object != null && !p.Disconnected && p.PlayerId != _playerWithPotatoId)
                    remainingPlayers.Add(p.Object);
            }

            if (remainingPlayers.Count > 1)
            {
                int nextIndex = Random.Range(0, remainingPlayers.Count);
                PlayerControl nextTarget = remainingPlayers[nextIndex];

                _playerWithPotatoId = nextTarget.PlayerId;
                _potatoDetonationTimer = 0f;
                _potatoCooldownTimer = PotatoTransferCooldown;
                _potatoBlackWarningTriggered = false;

                SetPlayerColorSecure(nextTarget, 4);
                Debug.Log($"[MMPuL Reforged] New potato: {nextTarget.Data.PlayerName}.");
            }
            else
            {
                _potatoGameActive = false;
                CoroutineManager.Instance.CoEndGameStart(true, GM.HotPotato);
            }
            return;
        }

        if (currentPotatoPlayer != null && !currentPotatoPlayer.Data.IsDead)
        {
            _potatoDetonationTimer += Time.deltaTime;

            float timeRemaining = PotatoDetonationTime - _potatoDetonationTimer;
            if (timeRemaining <= 3.0f && !_potatoBlackWarningTriggered)
            {
                _potatoBlackWarningTriggered = true;
                SetPlayerColorSecure(currentPotatoPlayer, 6);
            }

            if (_potatoDetonationTimer >= PotatoDetonationTime)
            {
                Debug.Log($"[MMPuL Reforged] Player {currentPotatoPlayer.Data.PlayerName} exploded");

                currentPotatoPlayer.RpcSetRole(RoleTypes.CrewmateGhost, true);

                List<PlayerControl> remainingPlayers = new();
                foreach (var p in GameData.Instance.AllPlayers)
                {
                    if (p != null && !p.IsDead && p.Object != null && p.PlayerId != _playerWithPotatoId)
                        remainingPlayers.Add(p.Object);
                }

                if (remainingPlayers.Count > 1)
                {
                    int nextIndex = Random.Range(0, remainingPlayers.Count);
                    PlayerControl nextTarget = remainingPlayers[nextIndex];

                    _playerWithPotatoId = nextTarget.PlayerId;
                    _potatoDetonationTimer = 0f;
                    _potatoCooldownTimer = PotatoTransferCooldown;
                    _potatoBlackWarningTriggered = false;

                    SetPlayerColorSecure(nextTarget, 4);
                }
                else
                {
                    _potatoGameActive = false;
                    CoroutineManager.Instance.CoEndGameStart(true, GM.HotPotato);
                }
                return;
            }

            if (_potatoCooldownTimer <= 0f)
            {
                foreach (var p in GameData.Instance.AllPlayers)
                {
                    if (p == null || p.IsDead || p.Object == null || p.PlayerId == _playerWithPotatoId) continue;

                    if (IsInRange(currentPotatoPlayer, p.Object, PotatoTransferDistance))
                    {
                        PlayerControl oldPotatoOwner = currentPotatoPlayer;
                        PlayerControl newPotatoOwner = p.Object;

                        _playerWithPotatoId = newPotatoOwner.PlayerId;
                        _potatoCooldownTimer = PotatoTransferCooldown;

                        _potatoBlackWarningTriggered = false;

                        SetPlayerColorSecure(oldPotatoOwner, 10);
                        SetPlayerColorSecure(newPotatoOwner, 4);

                        Debug.Log($"[MMPuL Reforged] Potato given by {oldPotatoOwner.Data.PlayerName} to {newPotatoOwner.Data.PlayerName}");
                        break;
                    }
                }
            }
        }
    }
}
