using AmongUs.GameOptions;
using BepInEx.Unity.IL2CPP.Utils.Collections;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static mmpul.src.Utils.CustomNetworkHelper;
using static mmpul.src.Utils.Helpers;
using static mmpul.src.Utils.States;

namespace mmpul.src.Utils;

public class CoroutineManager : MonoBehaviour
{
    public CoroutineManager(IntPtr ptr) : base(ptr) { }

    public static CoroutineManager Instance;

    public void Awake()
    {
        Instance = this;
    }

    public void CoVentDesyncFixStart(PlayerControl p, int ventId)
    {
        StartCoroutine(CoVentDesyncFix(p, ventId).WrapToIl2Cpp());
    }
    public IEnumerator CoVentDesyncFix(PlayerControl p, int ventId)
    {
        yield return new WaitForSeconds(1f);
        p.MyPhysics.RpcBootFromVent(ventId);
    }
    public bool IsEndingGame { get; set; }
    public void CoEndGameStart(bool teamwin = false, GM gm = GM.Classic, float waitsec = 1f, bool discon = false)
    {
        if (IsEndingGame) return;
        IsEndingGame = true;
        StartCoroutine(CoEndGame(teamwin, gm, waitsec, discon).WrapToIl2Cpp());
    }
    public IEnumerator CoEndGame(bool teamwin = false, GM gm = GM.Classic, float waitsec = 1f, bool discon = false)
    {
        yield return new WaitForSeconds(0.2f);
        string impP = "";
        string crwP = "";
        MultiModePlugin.ChatWinText = "";
        if (gm == GM.Zombie)
        {
            var tc = MultiModePlugin.TrackedColors;
            BatchedMessage batch = new();
            foreach (PlayerControl player in PlayerControl.AllPlayerControls)
            {
                if (player == null || player.Data == null) continue;
                if (!tc.TryGetValue(player.PlayerId, out int colorId))
                    continue;
                if (colorId == 2)
                {
                    batch.QueueSetRole(player, RoleTypes.ImpostorGhost, true);
                    impP += $"\t{player.Data.PlayerName}\n";
                }
                else
                {
                    batch.QueueSetRole(player, RoleTypes.CrewmateGhost, true);
                    crwP += $"\t{player.Data.PlayerName}\n";
                }
            }
            batch.FinishBatch();
        }
        if (gm == GM.HotPotato)
        {
            BatchedMessage batch = new();
            foreach (PlayerControl player in PlayerControl.AllPlayerControls)
            {
                if (player == null || player.Data == null) continue;
                if (player.Data.IsDead)
                {
                    batch.QueueSetRole(player, RoleTypes.CrewmateGhost, true);
                    crwP += $"\t{player.Data.PlayerName}\n";
                }
                else
                {
                    batch.QueueSetRole(player, RoleTypes.ImpostorGhost, true);
                    impP += $"\t{player.Data.PlayerName}\n";
                }
            }
            batch.FinishBatch();
        }
        if (gm == GM.FreezeTag)
        {
            var tc = MultiModePlugin.TrackedColors;
            BatchedMessage batch = new();
            foreach (PlayerControl player in PlayerControl.AllPlayerControls)
            {
                if (player == null || player.Data == null) continue;
                if (!tc.TryGetValue(player.PlayerId, out int colorId))
                    continue;
                if (colorId == 0)
                {
                    batch.QueueSetRole(player, RoleTypes.ImpostorGhost, true);
                    impP += $"\t{player.Data.PlayerName}\n";
                }
                else
                {
                    batch.QueueSetRole(player, RoleTypes.CrewmateGhost, true);
                    crwP += $"\t{player.Data.PlayerName}\n";
                }
            }
            batch.FinishBatch();
        }
        if (gm == GM.Traffic)
        {
            var tc = MultiModePlugin.TrackedColors;
            BatchedMessage batch = new();
            foreach (PlayerControl player in PlayerControl.AllPlayerControls)
            {
                if (player == null || player.Data == null) continue;
                if (!tc.TryGetValue(player.PlayerId, out int colorId))
                    continue;
                if (colorId == 10)
                {
                    batch.QueueSetRole(player, RoleTypes.ImpostorGhost, true);
                    impP += $"\t{player.Data.PlayerName}\n";
                }
                else
                {
                    batch.QueueSetRole(player, RoleTypes.CrewmateGhost, true);
                    crwP += $"\t{player.Data.PlayerName}\n";
                }
            }
            batch.FinishBatch();
        }
        if (gm == GM.FFA)
        {
            BatchedMessage batch = new();
            foreach (PlayerControl player in PlayerControl.AllPlayerControls)
            {
                if (player == null || player.Data == null) continue;

                bool isWinner = false;
                if (IsTeamFFAActive && WinningTeamId != -1)
                {
                    isWinner = MultiModePlugin.playerTeams.TryGetValue(player.PlayerId, out int tId) && tId == WinningTeamId;
                }
                else
                {
                    isWinner = !player.Data.IsDead;
                }

                if (isWinner)
                {
                    batch.QueueSetRole(player, RoleTypes.ImpostorGhost, true);
                    impP += $"\t{player.Data.PlayerName}{MultiModePlugin.KillsSuffix(player.PlayerId)}\n";
                }
                else
                {
                    batch.QueueSetRole(player, RoleTypes.CrewmateGhost, true);
                    crwP += $"\t{player.Data.PlayerName}{MultiModePlugin.KillsSuffix(player.PlayerId)}\n";
                }
            }
            batch.FinishBatch();
            WinningTeamId = -1;
        }
        if (gm == GM.CNR)
        {
            var tc = MultiModePlugin.TrackedColors;
            BatchedMessage batch = new();
            foreach (PlayerControl player in PlayerControl.AllPlayerControls)
            {
                if (player == null || player.Data == null) continue;
                if (!tc.TryGetValue(player.PlayerId, out int colorId))
                    continue;
                if (colorId == 1)
                {
                    batch.QueueSetRole(player, RoleTypes.ImpostorGhost, true);
                    impP += $"\t{player.Data.PlayerName}\n";
                }
                else
                {
                    batch.QueueSetRole(player, RoleTypes.CrewmateGhost, true);
                    crwP += $"\t{player.Data.PlayerName}\n";
                }
            }
            batch.FinishBatch();
        }
        if (gm == GM.RoomRush)
        {
            BatchedMessage batch = new();
            foreach (PlayerControl player in PlayerControl.AllPlayerControls)
            {
                if (player == null || player.Data == null) continue;
                if (!player.Data.IsDead && ActivePlayers.Contains(player))
                {
                    batch.QueueSetRole(player, RoleTypes.ImpostorGhost, true);
                    impP += $"\t{player.Data.PlayerName}\n";
                }
                else
                {
                    batch.QueueSetRole(player, RoleTypes.CrewmateGhost, true);
                    crwP += $"\t{player.Data.PlayerName}\n";
                }
            }
            batch.FinishBatch();
        }
        if (gm == GM.Hitman)
        {
            MultiModePlugin.hitmanGameActive = false;
            BatchedMessage batch = new();
            foreach (PlayerControl player in PlayerControl.AllPlayerControls)
            {
                if (player == null || player.Data == null) continue;

                if (!player.Data.IsDead)
                {
                    batch.QueueSetRole(player, RoleTypes.ImpostorGhost, true);
                    impP += $"\t{player.Data.PlayerName}{MultiModePlugin.KillsSuffix(player.PlayerId)}\n";
                }
                else
                {
                    batch.QueueSetRole(player, RoleTypes.CrewmateGhost, true);
                    crwP += $"\t{player.Data.PlayerName}{MultiModePlugin.KillsSuffix(player.PlayerId)}\n";
                }
            }
            batch.FinishBatch();
        }
        BuildChatWinText(impP, crwP, gm, teamwin, discon);
        yield return new WaitForSeconds(waitsec);
        if (!discon)
        {
            if (teamwin)
            {
                Debug.Log($"[MMPuL Reforged] CoEndGame impostors wins.");
                if (GameOptionsManager.Instance.CurrentGameOptions.GameMode == GameModes.HideNSeek) GameManager.Instance.RpcEndGame(GameOverReason.HideAndSeek_ImpostorsByKills, false);
                else GameManager.Instance.RpcEndGame(GameOverReason.ImpostorsByKill, false);
            }
            else
            {
                Debug.Log($"[MMPuL Reforged] CoEndGame crewmate wins.");
                if (GameOptionsManager.Instance.CurrentGameOptions.GameMode == GameModes.HideNSeek) GameManager.Instance.RpcEndGame(GameOverReason.HideAndSeek_CrewmatesByTimer, false);
                else GameManager.Instance.RpcEndGame(GameOverReason.CrewmatesByTask, false);
            }
        }
        else
        {
            UnityEngine.Debug.Log($"[MMPuL Reforged] CoEndGame disconnect");
            GameManager.Instance.RpcEndGame(GameOverReason.ImpostorDisconnect, false);
        }
        IsEndingGame = false;
    }

    public void CoChaosModeStart()
    {
        StartCoroutine(CoChaosMode().WrapToIl2Cpp());
    }
    public IEnumerator CoChaosMode()
    {
        yield return new WaitForSeconds(10f);

        while (GameManager.Instance != null && AmongUsClient.Instance.GameState == AmongUsClient.GameStates.Started && IsChaosActive)
        {
            var livePlayers = new List<PlayerControl>();
            foreach (var p in GameData.Instance.AllPlayers)
            {
                if (p != null && p.Object != null && !p.IsDead)
                {
                    livePlayers.Add(p.Object);
                }
            }

            if (livePlayers.Count > 0)
            {
                PlayerControl target = livePlayers[UnityEngine.Random.Range(0, livePlayers.Count)];
                int eventType = UnityEngine.Random.Range(0, 3);
                if (eventType >= 2 && !target.Data.Role.IsImpostor) { eventType = UnityEngine.Random.Range(0, 2); }
                Debug.Log($"[MMPuL Reforged] For {target.Data.PlayerName} event {eventType}");
                switch (eventType)
                {
                    case 0:
                        float newSpeed = UnityEngine.Random.Range(0.5f, 3.0f);
                        ApplyChaosSetting(target, FloatOptionNames.PlayerSpeedMod, newSpeed);
                        Debug.Log($"[MMPuL Reforged] {target.Data.PlayerName} new speed {newSpeed}");
                        break;
                    case 1:
                        float newVision = UnityEngine.Random.Range(0.35f, 1.5f);
                        if (target.Data.Role.IsImpostor) { ApplyChaosSetting(target, FloatOptionNames.ImpostorLightMod, newVision); }
                        else { ApplyChaosSetting(target, FloatOptionNames.CrewLightMod, newVision); }
                        Debug.Log($"[MMPuL Reforged] {target.Data.PlayerName} new vision {newVision}");
                        break;
                    case 2:
                        float newKill = UnityEngine.Random.Range(1f, 25f);
                        ApplyChaosSetting(target, FloatOptionNames.KillCooldown, newKill);
                        RoleTypes currentRole = target.Data.RoleType;
                        target.RpcSetRole(currentRole, true);
                        Debug.Log($"[MMPuL Reforged] {target.Data.PlayerName} new kill cooldown {newKill}");
                        break;
                }
            }

            yield return new WaitForSeconds(ChaosInterval);
        }

        IsChaosActive = false;
        Debug.Log("[MMPuL Reforged] Chaos mode is over.");
    }
    public static void ApplyChaosSetting(PlayerControl player, FloatOptionNames optionName, float value)
    {
        if (player == PlayerControl.LocalPlayer)
        {
            GameManager.Instance.LogicOptions.currentGameOptions.SetFloat(optionName, value);
        }
        else
        {
            IGameOptions publicOptions = CreateCloneOptions(GameManager.Instance.LogicOptions.currentGameOptions);
            publicOptions.SetFloat(optionName, value);
            SendPrivateOptions(publicOptions, player.OwnerId);
        }
    }


    public void CoSSPartyStart(PlayerControl target)
    {
        StartCoroutine(CoSSParty(target).WrapToIl2Cpp());
    }
    public IEnumerator CoSSParty(PlayerControl target)
    {
        foreach (PlayerControl player in PlayerControl.AllPlayerControls)
        {
            if (target == null) { target = PlayerControl.AllPlayerControls[UnityEngine.Random.Range(0, PlayerControl.AllPlayerControls.Count)]; }
            if (player == null || player.Data == null) continue;
            if (player.shapeshiftTargetPlayerId == player.PlayerId) continue;

            BatchedMessage batch = new();
            RoleTypes currentRole = player.Data.RoleType;

            batch.QueueSetRole(player, RoleTypes.Shapeshifter, true);
            if (player.Data.IsDead)
            {
                batch.QueueShapeshift(player, player, false);
                Debug.Log($"[MMPuL Reforged] {player.Data.PlayerName} shifted to self");
            }
            else
            {
                batch.QueueShapeshift(player, target, false);
                Debug.Log($"[MMPuL Reforged] {player.Data.PlayerName} sfiting to {target.Data.PlayerName}");
            }

            batch.QueueSetRole(player, currentRole, true);

            batch.FinishBatch();
            yield return Effects.Wait(0.05f);
        }
    }

    public void CoSSPartySwapStart()
    {
        StartCoroutine(CoSSPartySwap().WrapToIl2Cpp());
    }
    public IEnumerator CoSSPartySwap()
    {
        List<PlayerControl> players = new();

        foreach (PlayerControl p in PlayerControl.AllPlayerControls)
        {
            players.Add(p);
        }

        if (players.Count < 2)
            yield break;

        List<PlayerControl> targets = new();

        foreach (PlayerControl p in players)
        {
            targets.Add(p);
        }

        do
        {
            targets = new List<PlayerControl>(players);

            for (int i = targets.Count - 1; i > 0; i--)
            {
                int j = UnityEngine.Random.Range(0, i + 1);
                (targets[i], targets[j]) = (targets[j], targets[i]);
            }

        } while (HasSelfTarget(players, targets));

        for (int i = 0; i < players.Count; i++)
        {
            PlayerControl player = players[i];
            PlayerControl target = targets[i];

            if (player == null || player.Data == null) continue;
            if (target == null || target.Data == null) continue;
            if (player.shapeshiftTargetPlayerId == player.PlayerId) continue;
            BatchedMessage batch = new BatchedMessage();
            RoleTypes currentRole = player.Data.RoleType;

            batch.QueueSetRole(player, RoleTypes.Shapeshifter, true);
            if (player.Data.IsDead)
            {
                batch.QueueShapeshift(player, player, false);
                Debug.Log($"[MMPuL Reforged] {player.Data.PlayerName} shifted to self");
            }
            else
            {
                batch.QueueShapeshift(player, target, false);
                Debug.Log($"[MMPuL Reforged] {player.Data.PlayerName} shifted to {target.Data.PlayerName}");
            }
            batch.QueueSetRole(player, currentRole, true);

            batch.FinishBatch();
            yield return Effects.Wait(0.05f);
        }
    }
    public bool HasSelfTarget(List<PlayerControl> players, List<PlayerControl> targets)
    {
        for (int i = 0; i < players.Count; i++)
        {
            if (players[i] == targets[i])
                return true;
        }

        return false;
    }
    public void CoSSPartyGhostBackStart()
    {
        StartCoroutine(CoSSPartyGhostBack().WrapToIl2Cpp());
    }
    public IEnumerator CoSSPartyGhostBack()
    {
        foreach (PlayerControl player in PlayerControl.AllPlayerControls)
        {
            if (player == null || player.Data == null) continue;
            if (!player.Data.IsDead) continue;
            if (player.shapeshiftTargetPlayerId == player.PlayerId) continue;
            BatchedMessage batch = new();
            RoleTypes currentRole = player.Data.RoleType;

            batch.QueueSetRole(player, RoleTypes.Shapeshifter, true);
            batch.QueueShapeshift(player, player, false);
            Debug.Log($"[MMPuL Reforged] {player.Data.PlayerName} shifted to self");

            batch.QueueSetRole(player, currentRole, true);

            batch.FinishBatch();
            yield return Effects.Wait(0.05f);
        }
    }

    public void CoFFAModeStart()
    {
        StartCoroutine(CoFFAMode().WrapToIl2Cpp());
    }
    public IEnumerator CoFFAMode()
    {
        if (IsTeamFFAActive)
        {
            List<PlayerControl> allPlayers = new();
            foreach (PlayerControl p in PlayerControl.AllPlayerControls)
            {
                if (p != null && p.Data != null && !p.Data.Disconnected)
                {
                    allPlayers.Add(p);
                }
            }

            for (int i = allPlayers.Count - 1; i > 0; i--)
            {
                int j = UnityEngine.Random.Range(0, i + 1);
                (allPlayers[i], allPlayers[j]) = (allPlayers[j], allPlayers[i]);
            }

            var (_, _, strTeams, teamDistribution) = GetTeamDistribution(MultiModePlugin.selectedTeamsFFA, allPlayers.Count);
            Debug.Log($"[MMPuL Reforged] Starting team FFA. Setting: {strTeams}");


            MultiModePlugin.playerTeams.Clear();
            int currentIndex = 0;

            for (int teamId = 0; teamId < teamDistribution.Length; teamId++)
            {
                int countInTeam = teamDistribution[teamId];
                for (int k = 0; k < countInTeam; k++)
                {
                    if (currentIndex < allPlayers.Count)
                    {
                        MultiModePlugin.playerTeams[allPlayers[currentIndex].PlayerId] = teamId;
                        currentIndex++;
                    }
                }
            }

            foreach (PlayerControl player in allPlayers)
            {
                int myTeam = MultiModePlugin.playerTeams[player.PlayerId];
                BatchedMessage batch = new(player.Data.ClientId);

                foreach (PlayerControl target in allPlayers)
                {
                    bool isTeammate = MultiModePlugin.playerTeams[target.PlayerId] == myTeam;
                    RoleTypes roleToAssign = isTeammate ? RoleTypes.Impostor : RoleTypes.Crewmate;

                    batch.QueueSetRole(target, roleToAssign, false);
                    Debug.Log($"[MMPuL Reforged] {target.Data.PlayerName} (Team {MultiModePlugin.playerTeams[target.PlayerId] + 1}) set {roleToAssign} for {player.Data.PlayerName}");
                }

                batch.FinishBatch();
                yield return Effects.Wait(0.05f);
            }
        }
        else
        {
            foreach (PlayerControl player in PlayerControl.AllPlayerControls)
            {
                BatchedMessage batch = new(player.Data.ClientId);

                batch.QueueSetRole(player, RoleTypes.Impostor, false);
                Debug.Log($"[MMPuL Reforged] {player.Data.PlayerName} set impostor for {player.Data.PlayerName}");

                foreach (PlayerControl p in PlayerControl.AllPlayerControls)
                {
                    if (p == player) continue;
                    batch.QueueSetRole(p, RoleTypes.Crewmate, false);
                    Debug.Log($"[MMPuL Reforged] {p.Data.PlayerName} set crewmate for {player.Data.PlayerName}");
                }

                batch.FinishBatch();
                yield return Effects.Wait(0.05f);
            }
        }

        BatchedMessage batch1 = new();
        foreach (PlayerControl player in PlayerControl.AllPlayerControls)
        {
            batch1.QueueSetRole(player, RoleTypes.Impostor, false);
        }
        batch1.FinishBatch();
    }

    public void CoClearTaskStart(NetworkedPlayerInfo p)
    {
        StartCoroutine(CoClearTask(p).WrapToIl2Cpp());
    }
    public IEnumerator CoClearTask(NetworkedPlayerInfo p)
    {
        Debug.Log($"[MMPuL Reforged] Waiting for clean up tasks");
        while (HudManager.Instance.IsIntroDisplayed) yield return null;
        if (p == null) yield break;

        p.RpcSetTasks(Array.Empty<byte>());
        Debug.Log($"[MMPuL Reforged] Tasks cleaned for {p.PlayerName}");
    }

    public void CoHitmanStart()
    {
        StartCoroutine(CoHitman().WrapToIl2Cpp());
    }
    public IEnumerator CoHitman()
    {
        float matchDuration = hitmanMatchDuration;
        int myMatchId = MultiModePlugin.hitmanMatchId;
        yield return new WaitForSeconds(5f);
        while (HudManager.Instance != null && HudManager.Instance.IsIntroDisplayed) yield return null;
        float startTime = Time.time;
        while (MultiModePlugin.hitmanGameActive)
        {
            if (myMatchId != MultiModePlugin.hitmanMatchId || ShipStatus.Instance == null || AmongUsClient.Instance.GameState != AmongUsClient.GameStates.Started) yield break;
            if (Time.time - startTime >= matchDuration)
            {
                MultiModePlugin.hitmanGameActive = false;
                CoEndGameStart(true, GM.Hitman, 2f, true);
                yield break;
            }
            yield return null;
        }
    }

    public void ClearTaskForRoomRush()
    {
        BatchedMessage batch = new BatchedMessage();
        foreach (PlayerControl player in PlayerControl.AllPlayerControls) { if (!player.Data.IsDead) { batch.QueueSetTasks(player.Data, new byte[] { }); } } // голубой
        batch.FinishBatch();
    }
    public void SetTaskForRoomRush(byte[] task)
    {
        BatchedMessage batch = new BatchedMessage();
        foreach (PlayerControl player in PlayerControl.AllPlayerControls) { if (!player.Data.IsDead) { batch.QueueSetTasks(player.Data, task); batch.QueueSetColor(player, 10); } } // голубой
        batch.FinishBatch();
    }

    public List<PlayerControl> ActivePlayers = new();

    public void CoRoomRushStart()
    {
        StartCoroutine(CoRoomRush().WrapToIl2Cpp());
    }
    public IEnumerator CoRoomRush()
    {
        yield return new WaitForSeconds(5f);

        while (HudManager.Instance.IsIntroDisplayed)
            yield return null;

        if (AmongUsClient.Instance.GameState != AmongUsClient.GameStates.Started) yield break;
        RoomRushActive = true;

        byte mapId = GameManager.Instance.LogicOptions.MapId;

        if (!MapRoomTaskIds.ContainsKey(mapId))
        {
            Debug.LogError($"[MMPuL Reforged] the map {mapId} is unsupported yet");
            RoomRushActive = false;
            yield break;
        }

        var availableRooms = MapRoomTaskIds[mapId];

        ActivePlayers.Clear();
        foreach (var player in PlayerControl.AllPlayerControls)
        {
            if (player != null && player.Data != null && !player.Data.IsDead && !player.Data.Disconnected)
            {
                ActivePlayers.Add(player);
            }
        }

        List<SystemTypes> roomKeys = new(availableRooms.Keys);

        SystemTypes? forbiddenFirstRoom = null;
        if (mapId == 0 || mapId == 3) forbiddenFirstRoom = SystemTypes.Cafeteria;
        else if (mapId == 1) forbiddenFirstRoom = SystemTypes.Launchpad;
        else if (mapId == 2) forbiddenFirstRoom = SystemTypes.Dropship;

        SystemTypes currentTargetRoom;
        do
        {
            currentTargetRoom = roomKeys[UnityEngine.Random.Range(0, roomKeys.Count)];
        }
        while (forbiddenFirstRoom.HasValue && currentTargetRoom == forbiddenFirstRoom.Value && roomKeys.Count > 1);
        bool firstRound = true;

        while (RoomRushActive && AmongUsClient.Instance.GameState == AmongUsClient.GameStates.Started)
        {
            ActivePlayers.RemoveAll(p => p == null || p.Data == null || p.Data.IsDead || p.Data.Disconnected);

            if (ActivePlayers.Count <= 1)
            {
                break;
            }

            SystemTypes nextRoom = currentTargetRoom;
            if (firstRound)
            {
                firstRound = false;
            }
            else if (roomKeys.Count > 1)
            {
                do
                {
                    nextRoom = roomKeys[UnityEngine.Random.Range(0, roomKeys.Count)];
                } while (nextRoom == currentTargetRoom);
            }
            currentTargetRoom = nextRoom;

            byte taskId = availableRooms[currentTargetRoom];

            ClearTaskForRoomRush();
            yield return new WaitForSeconds(0.25f);
            SetTaskForRoomRush(new byte[] { taskId });

            List<PlayerControl> reachedPlayers = new();
            float timer = RoomRushTimer;

            int maxAllowedToSave = ActivePlayers.Count - 1;

            while (timer > 0f && RoomRushActive && AmongUsClient.Instance.GameState == AmongUsClient.GameStates.Started)
            {
                timer -= Time.deltaTime;

                for (int i = ActivePlayers.Count - 1; i >= 0; i--)
                {
                    var player = ActivePlayers[i];

                    if (player == null || player.Data == null || player.Data.IsDead || player.Data.Disconnected)
                    {
                        reachedPlayers.Remove(player);
                        ActivePlayers.RemoveAt(i);
                        continue;
                    }

                    bool isInRoom = IsPlayerInTargetRoom(player, currentTargetRoom);
                    bool isAlreadySaved = reachedPlayers.Contains(player);

                    if (isInRoom && !isAlreadySaved)
                    {
                        if (reachedPlayers.Count < maxAllowedToSave)
                        {
                            reachedPlayers.Add(player);
                            player.RpcSetColor(11);
                        }
                    }
                    else if (!isInRoom && isAlreadySaved)
                    {
                        reachedPlayers.Remove(player);
                        player.RpcSetColor(10);
                    }
                }

                if (ActivePlayers.Count <= 1)
                {
                    break;
                }

                maxAllowedToSave = ActivePlayers.Count - 1;
                if (reachedPlayers.Count >= maxAllowedToSave && maxAllowedToSave > 0)
                {
                    yield return new WaitForSeconds(0.25f);
                    timer -= 0.25f;

                    bool allStillInRoom = reachedPlayers.Count >= maxAllowedToSave;
                    foreach (var rp in reachedPlayers)
                    {
                        if (!IsPlayerInTargetRoom(rp, currentTargetRoom)) { allStillInRoom = false; break; }
                    }
                    if (allStillInRoom)
                    {
                        break;
                    }
                }

                yield return null;
            }

            if (ActivePlayers.Count <= 1)
            {
                break;
            }

            List<PlayerControl> failedPlayers = new();
            foreach (var player in ActivePlayers)
            {
                if (!reachedPlayers.Contains(player))
                {
                    failedPlayers.Add(player);
                }
            }

            if (failedPlayers.Count > 0)
            {
                BatchedMessage deathBatch = new();
                foreach (var player in failedPlayers)
                {

                    deathBatch.QueueSetRole(player, RoleTypes.CrewmateGhost, true);
                    ActivePlayers.Remove(player);
                }
                deathBatch.FinishBatch();
            }

            yield return new WaitForSeconds(0.75f);
        }

        RoomRushActive = false;

        ActivePlayers.RemoveAll(p => p == null || p.Data == null || p.Data.IsDead || p.Data.Disconnected);

        if (AmongUsClient.Instance.GameState != AmongUsClient.GameStates.Started) yield break;

        if (ActivePlayers.Count == 1) Debug.Log($"[MMPuL Reforged] Winner: {ActivePlayers[0].Data.PlayerName}");
        else Debug.Log("[MMPuL Reforged] No one survived.");
        Instance.CoEndGameStart(true, GM.RoomRush);
    }

}

