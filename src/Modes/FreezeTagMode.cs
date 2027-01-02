

using AmongUs.GameOptions;
using mmpul.src.Utils;
using System.Collections.Generic;
using UnityEngine;
using static mmpul.src.Utils.Helpers;
using static mmpul.src.Utils.States;

namespace mmpul.src.Modes;

public static class FreezeTagMode
{
    public static bool _freezeTagGameActive = false;
    public static float _freezeTagGlobalTimer = 0f;
    public static bool _freezeTagStarted = false;
    public static Dictionary<byte, float> FrozenTimers = new();
    public static Dictionary<byte, float> PlayerCooldowns = new();
    public static List<byte> TaggerIds = new();


    public static void UpdateFreezeTagMode()
    {
        if (!_freezeTagGameActive) return;
        if (HudManager.Instance.IsIntroDisplayed) return;

        _freezeTagGlobalTimer += Time.deltaTime;

        if (!_freezeTagStarted)
        {
            List<PlayerControl> pool = new();
            foreach (var p in GameData.Instance.AllPlayers)
            {
                if (p != null && !p.IsDead && p.Object != null) pool.Add(p.Object);
            }

            if (pool.Count > 0)
            {
                int targetAmount = System.Math.Min(TaggerCount, pool.Count - 1);
                if (targetAmount <= 0) targetAmount = 1;

                for (int i = 0; i < targetAmount; i++)
                {
                    int randIndex = Random.Range(0, pool.Count);
                    PlayerControl pickedTagger = pool[randIndex];

                    TaggerIds.Add(pickedTagger.PlayerId);
                    pool.RemoveAt(randIndex);

                    SetPlayerColorSecure(pickedTagger, 0);
                    PlayerCooldowns[pickedTagger.PlayerId] = 5f;
                    Debug.Log($"[MMPuL Reforged] Player {pickedTagger.Data.PlayerName} became a tagger.");
                }

                foreach (var crew in pool)
                {
                    SetPlayerColorSecure(crew, 11);
                }

                _freezeTagStarted = true;
            }
            return;
        }

        if (_freezeTagGlobalTimer >= (FreezeMatchDuration + 10f)) 
        {
            _freezeTagGameActive = false;
            Debug.Log("[MMPuL Reforged] Freeze Tag time is out.");
            CoroutineManager.Instance.CoEndGameStart(false, GM.FreezeTag);
            return;
        }

        var allPlayers = GameData.Instance.AllPlayers;

        bool activeTaggersLeft = false;

        for (int i = 0; i < allPlayers.Count; i++)
        {
            var p = allPlayers[i];

            if (p == null || p.Object == null || p.IsDead || p.Disconnected)
                continue;

            if (TaggerIds.Contains(p.PlayerId))
            {
                activeTaggersLeft = true;
                break;
            }
        }

        if (!activeTaggersLeft && _freezeTagStarted)
        {
            _freezeTagGameActive = false;

            Debug.Log("[MMPuL Reforged] All taggers left. Survived wins!");

            CoroutineManager.Instance.CoEndGameStart(false, GM.FreezeTag);
            return;
        }

        for (int i = 0; i < allPlayers.Count; i++)
        {
            var p = allPlayers[i];
            if (p == null || p.Object == null || p.IsDead) continue;

            byte pid = p.PlayerId;
            if (PlayerCooldowns.ContainsKey(pid) && PlayerCooldowns[pid] > 0f)
            {
                PlayerCooldowns[pid] -= Time.deltaTime;
            }
        }

        bool activeCrewmatesLeft = false;

        for (int i = 0; i < allPlayers.Count; i++)
        {
            var p = allPlayers[i];
            if (p == null || p.Object == null || p.IsDead) continue;

            byte pid = p.PlayerId;
            int color = GetPlayerColor(p.Object);

            if (color == 10)
            {
                if (!FrozenTimers.ContainsKey(pid)) FrozenTimers[pid] = 0f;
                FrozenTimers[pid] += Time.deltaTime;

                if (FrozenTimers[pid] >= FreezeDeathTime)
                {
                    Debug.Log($"[MMPuL Reforged] {p.PlayerName} frozen to death.");

                    p.Object.RpcSetRole(RoleTypes.CrewmateGhost, true);
                    if (p.Object == PlayerControl.LocalPlayer)
                    {
                        GameManager.Instance.LogicOptions.currentGameOptions.SetFloat(FloatOptionNames.PlayerSpeedMod, 3f);
                    }
                    else
                    {
                        IGameOptions publicOptions = CustomNetworkHelper.CreateCloneOptions(GameManager.Instance.LogicOptions.currentGameOptions);
                        publicOptions.SetFloat(FloatOptionNames.PlayerSpeedMod, 3f);
                        CustomNetworkHelper.SendPrivateOptions(publicOptions, p.Object.OwnerId);
                    }
                    FrozenTimers.Remove(pid);
                    continue;
                }
            }
            else if (color == 11 && !TaggerIds.Contains(pid) && !p.Disconnected)
            {
                activeCrewmatesLeft = true;
            }
        }

        if (!activeCrewmatesLeft && _freezeTagStarted)
        {
            _freezeTagGameActive = false;
            Debug.Log("[MMPuL Reforged] Everyone is dead, taggers wins!");
            CoroutineManager.Instance.CoEndGameStart(true, GM.FreezeTag);
            return;
        }

        for (int i = 0; i < allPlayers.Count; i++)
        {
            var p1 = allPlayers[i];
            if (p1 == null || p1.Object == null || p1.IsDead) continue;

            bool isP1Tagger = TaggerIds.Contains(p1.PlayerId);
            int p1Color = GetPlayerColor(p1.Object);

            for (int j = i + 1; j < allPlayers.Count; j++)
            {
                var p2 = allPlayers[j];
                if (p2 == null || p2.Object == null || p2.IsDead) continue;

                bool isP2Tagger = TaggerIds.Contains(p2.PlayerId);
                int p2Color = GetPlayerColor(p2.Object);

                if ((isP1Tagger && !isP2Tagger && p2Color == 11) || (isP2Tagger && !isP1Tagger && p1Color == 11))
                {
                    if (IsInRange(p1.Object, p2.Object, FreezeDistance))
                    {
                        var tagger = isP1Tagger ? p1 : p2;
                        var crew = isP1Tagger ? p2 : p1;

                        float cd = 0f;
                        PlayerCooldowns.TryGetValue(tagger.PlayerId, out cd);

                        if (cd <= 0f)
                        {
                            SetPlayerColorSecure(crew.Object, 10); 
                            PlayerCooldowns[tagger.PlayerId] = TaggerFreezeCooldown;
                            PlayerCooldowns[crew.PlayerId] = 9999f;
                            FrozenTimers[crew.PlayerId] = 0f; 
                            Debug.Log($"[MMPuL Reforged] {tagger.PlayerName} freezed {crew.PlayerName}");
                        }
                    }
                }

                if ((p1Color == 11 && p2Color == 10) || (p2Color == 11 && p1Color == 10))
                {
                    var helper = (p1Color == 11) ? p1 : p2;
                    var frozen = (p1Color == 10) ? p1 : p2;

                    if (TaggerIds.Contains(helper.PlayerId)) continue;

                    if (IsInRange(p1.Object, p2.Object, FreezeDistance))
                    {
                        PlayerCooldowns.TryGetValue(helper.PlayerId, out float cd);

                        if (cd <= 0f)
                        {
                            SetPlayerColorSecure(frozen.Object, 11);
                            PlayerCooldowns[helper.PlayerId] = CrewUnfreezeCooldown;
                            PlayerCooldowns[frozen.PlayerId] = CrewUnfreezeCooldown;
                            FrozenTimers.Remove(frozen.PlayerId);
                            Debug.Log($"[MMPuL Reforged] {helper.PlayerName} unfrozed {frozen.PlayerName}");
                            break;
                        }
                    }
                }
            }
        }
    }
}
