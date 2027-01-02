

using System.Collections.Generic;
using UnityEngine;

namespace mmpul.src.Modes;

public static class MiniGames
{
    public static float _miniGamesTimer = 0f;
    public static bool _miniGamesApplied = false;
    public static readonly Dictionary<byte, int> MiniGameCloneFails = new();
    public static bool MiniGameCloneActive = false;

    public static readonly Dictionary<byte, int> MiniGameSchoolFails = new();
    public static bool MiniGameSchoolActive = false;

    public static void UpdateMiniGamesMode()
    {
        if (_miniGamesApplied) return;

        _miniGamesTimer += Time.deltaTime;
        if (_miniGamesTimer >= 8f)
        {
            foreach (var p in GameData.Instance.AllPlayers)
            {
                if (p == null || p.Object == null) continue;

                bool isImpostor = p.Role != null && p.Role.IsImpostor;
                byte colorId = isImpostor ? (byte)0 : (byte)10;

                Utils.Helpers.SetPlayerColorSecure(p.Object, colorId);
            }
            _miniGamesApplied = true;
        }
    }
}
