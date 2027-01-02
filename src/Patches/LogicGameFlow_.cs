using HarmonyLib;
using System.Collections.Generic;
using static mmpul.src.Utils.Helpers;
using static mmpul.src.Utils.States;
using mmpul.src.Utils;

namespace mmpul.src.Patches;

[HarmonyPatch(typeof(LogicGameFlowNormal), nameof(LogicGameFlowNormal.CheckEndCriteria))]
public static class EndCriteriaPatch
{
    public static bool Prefix()
    {
        if (GameModeTab == 3 || GameModeTab == 4 || GameModeTab == 5 || GameModeTab == 6 || GameModeTab == 8 || GameModeTab == 9)
            return false;
        
        if (GameModeTab == 7)
        {
            if (IsTeamFFAActive)
            {
                HashSet<int> aliveTeams = new();

                foreach (PlayerControl player in PlayerControl.AllPlayerControls)
                {
                    if (player == null || player.Data == null || player.Data.Disconnected || player.Data.IsDead)
                        continue;

                    if (MultiModePlugin.playerTeams.TryGetValue(player.PlayerId, out int teamId))
                    {
                        aliveTeams.Add(teamId);

                        if (aliveTeams.Count > 1) return false;
                    }
                }

                if (aliveTeams.Count == 1)
                {
                    foreach (int id in aliveTeams)
                    {
                        WinningTeamId = id;
                    }
                    CoroutineManager.Instance.CoEndGameStart(true, GM.FFA);
                }
                else
                {
                    WinningTeamId = -1;
                    CoroutineManager.Instance.CoEndGameStart(true, GM.FFA);
                }
                return false;
            }
            else
            {

                int alivePlayers = 0;

                foreach (PlayerControl player in PlayerControl.AllPlayerControls)
                {
                    if (player != null && player.Data != null && !player.Data.Disconnected && !player.Data.IsDead)
                    {
                        alivePlayers++;
                        if (alivePlayers > 1) return false;
                    }
                }

                if (alivePlayers <= 1) CoroutineManager.Instance.CoEndGameStart(true, GM.FFA);         
                return false;
            }
        }

        if (GameModeTab == 10)
        {
            int alivePlayers = 0;

            foreach (PlayerControl player in PlayerControl.AllPlayerControls)
            {
                if (!player.Data.IsDead)
                {
                    alivePlayers++;

                    if (alivePlayers > 1) return false;
                }
            }
            if (alivePlayers <= 1)
            {
                CoroutineManager.Instance.CoEndGameStart(true, GM.Hitman, 2f);
            }
            return false;
        }
        return true;
    }
}
[HarmonyPatch(typeof(LogicGameFlowHnS), nameof(LogicGameFlowHnS.CheckEndCriteria))]
public static class HnSEndCriteriaPatch
{
    public static bool Prefix()
    {
        if (GameModeTab == 3 || GameModeTab == 4 || GameModeTab == 5 || GameModeTab == 6 || GameModeTab == 8 || GameModeTab == 9)
            return false;
        
        if (GameModeTab == 7)
        {
            if (IsTeamFFAActive)
            {
                HashSet<int> aliveTeams = new();

                foreach (PlayerControl player in PlayerControl.AllPlayerControls)
                {
                    if (player == null || player.Data == null || player.Data.Disconnected || player.Data.IsDead) continue;

                    if (MultiModePlugin.playerTeams.TryGetValue(player.PlayerId, out int teamId))
                    {
                        aliveTeams.Add(teamId);

                        if (aliveTeams.Count > 1) return false;
                    }
                }

                if (aliveTeams.Count == 1)
                {
                    foreach (int id in aliveTeams)
                    {
                        WinningTeamId = id;
                    }
                    CoroutineManager.Instance.CoEndGameStart(true, GM.FFA);
                }
                else
                {
                    WinningTeamId = -1;
                    CoroutineManager.Instance.CoEndGameStart(true, GM.FFA);
                }
                return false;
            }
            else
            {
                int alivePlayers = 0;

                foreach (PlayerControl player in PlayerControl.AllPlayerControls)
                {
                    if (player != null && player.Data != null && !player.Data.Disconnected && !player.Data.IsDead)
                    {
                        alivePlayers++;

                        if (alivePlayers > 1) return false;
                    }
                }

                if (alivePlayers <= 1)
                {
                    CoroutineManager.Instance.CoEndGameStart(true, GM.FFA);
                }
                return false;
            }
        }

        if (GameModeTab == 10)
        {
            int alivePlayers = 0;

            foreach (PlayerControl player in PlayerControl.AllPlayerControls)
            {
                if (!player.Data.IsDead)
                {
                    alivePlayers++;

                    if (alivePlayers > 1) return false;
                }
            }
            if (alivePlayers <= 1)
            {
                CoroutineManager.Instance.CoEndGameStart(true, GM.Hitman, 2f);
            }
            return false;
        }
        return true;
    }
}

