using AmongUs.GameOptions;
using HarmonyLib;
using System.Collections.Generic;
using System.Linq;
using static mmpul.src.Utils.CustomNetworkHelper;
using static mmpul.src.MultiModePlugin;
using static mmpul.src.Utils.States;
using mmpul.src.Utils;

namespace mmpul.src.Patches;

[HarmonyPatch(typeof(RoleManager), nameof(RoleManager.SelectRoles))]
public static class RoleManagerSelectRolesPatch
{
    public static bool Prefix()
    {
        KillCounts.Clear();
        ClassicImpLines.Clear();
        if (GameModeTab == 4 || GameModeTab == 5 || GameModeTab == 6 || GameModeTab == 8 || GameModeTab == 9)
        {
            foreach (PlayerControl p in PlayerControl.AllPlayerControls)
            {
                p.RpcSetRole(RoleTypes.Crewmate, false);
            }
            return false;
        }
        if (GameModeTab == 7)
        {
            IsFFAActive = true;
            IsTeamFFAActive = teamFFA;
            CoroutineManager.Instance.CoFFAModeStart();
            return false;
        }
        if (GameModeTab == 3)
        {
            var zombieImp = PlayerControl.AllPlayerControls[UnityEngine.Random.Range(0, PlayerControl.AllPlayerControls.Count)];
            _savedImpostorId = (sbyte)zombieImp.PlayerId;
            BatchedMessage batch = new(zombieImp.Data.ClientId);
            batch.QueueSetRole(zombieImp, RoleTypes.Impostor, false);
            batch.FinishBatch();
            foreach (PlayerControl p in PlayerControl.AllPlayerControls)
            {
                p.RpcSetRole(RoleTypes.Crewmate, false);
            }
            return false;
        }
        if (GameModeTab == 10)
        {
            hitmanTargets.Clear();
            hitmanGameActive = true;
            IsTeamFFAActive = false;
            CoroutineManager.Instance.CoFFAModeStart();
            BatchedMessage batch = new();
            foreach (PlayerControl p in PlayerControl.AllPlayerControls)
            {
                batch.QueueSetColor(p, 10);
            }
            batch.FinishBatch();
            List<byte> players = PlayerControl.AllPlayerControls.ToArray().Select(p => p.PlayerId).ToList();
            players = players.OrderBy(x => UnityEngine.Random.value).ToList();
            for (int i = 0; i < players.Count; i++)
            {
                hitmanTargets[players[i]] = players[(i + 1) % players.Count];
                var newRed = GameData.Instance.GetPlayerById(players[(i + 1) % players.Count]);
                var Hunter = GameData.Instance.GetPlayerById(players[i]);
                if (newRed != null && Hunter != null)
                {
                    BatchedMessage batch1 = new(Hunter.ClientId);
                    batch1.QueueSetColor(newRed.Object, 0);
                    batch1.FinishBatch();
                }
            }
            return false;
        }
        return true;
    }

    public static void Postfix()
    {
        ImpsStr = "";
        CrewStr = "";
        ClassicImpLines.Clear();
        foreach (var p in PlayerControl.AllPlayerControls)
        {
            string strRole = p.Data.Role.Role switch
            {
                RoleTypes.Crewmate => "Мирн",
                RoleTypes.Impostor => "Пред",
                RoleTypes.Scientist => "Уч",
                RoleTypes.Engineer => "Инж",
                RoleTypes.GuardianAngel => "Ангел",
                RoleTypes.Shapeshifter => "Морф",
                RoleTypes.CrewmateGhost => "Гост",
                RoleTypes.ImpostorGhost => "Гост",
                RoleTypes.Noisemaker => "Паник",
                RoleTypes.Phantom => "Фант",
                RoleTypes.Tracker => "След",
                RoleTypes.Detective => "Дек",
                RoleTypes.Viper => "Гадюк",
                RoleTypes.Judge => "Судья",
                RoleTypes.SpiritGuide => "Инф",
                _ => "?"
            };
            if (p.Data.Role.IsImpostor)
            {
                ImpsStr += $"\t{p.Data.PlayerName} ({strRole})\n";
                ClassicImpLines.Add(new KeyValuePair<byte, string>(p.PlayerId, $"{p.Data.PlayerName} ({strRole})"));
            }
            else
                CrewStr += $"\t{p.Data.PlayerName} ({strRole})\n";
        }
    }
}

