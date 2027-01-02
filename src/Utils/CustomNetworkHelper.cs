using AmongUs.GameOptions;
using AmongUs.InnerNet.GameDataMessages;
using Hazel;
using InnerNet;
using mmpul.src.UI;
using System;

namespace mmpul.src.Utils;

internal class CustomNetworkHelper
{
    public class BatchedMessage
    {
        public MessageWriter writer;
        public readonly int targetClientId;
        public bool skipLocalHandling = false;
        public BatchedMessage(int targetClientId = -1)
        {
            writer = MessageWriter.Get(SendOption.Reliable);
            this.targetClientId = targetClientId;
            if (targetClientId == -1)
            {
                writer.StartMessage(Tags.GameData);
                writer.Write(AmongUsClient.Instance.GameId);
            }
            else
            {
                writer.StartMessage(Tags.GameDataTo);
                writer.Write(AmongUsClient.Instance.GameId);
                writer.WritePacked(targetClientId);
            }
        }
        private bool IsGlobal
        {
            get { return !skipLocalHandling && targetClientId == (int)-1; }
        }

        private bool AmTarget
        {
            get { return !skipLocalHandling && targetClientId == AmongUsClient.Instance.ClientId; }
        }

        public void QueueSetRole(PlayerControl source, RoleTypes role, bool canOverride = false)
        {
            if (IsGlobal || AmTarget)
            {
                source.StartCoroutine(source.CoSetRole(role, canOverride));
                if (AmTarget) return;
            }

            writer.StartMessage((byte)GameDataTypes.RpcFlag);
            writer.WritePacked(source.NetId);
            writer.Write((byte)RpcCalls.SetRole);
            writer.Write((ushort)role);
            writer.Write(canOverride);
            writer.EndMessage();
        }

        public void QueueShapeshift(PlayerControl source, PlayerControl target, bool shouldAnimate)
        {
            source.Shapeshift(target, shouldAnimate);

            writer.StartMessage((byte)GameDataTypes.RpcFlag);
            writer.WritePacked(source.NetId);
            writer.Write((byte)RpcCalls.Shapeshift);
            writer.WriteNetObject(target);
            writer.Write(shouldAnimate);
            writer.EndMessage();
        }

        public void QueueSetTasks(NetworkedPlayerInfo player, byte[] tasks)
        {
            player.SetTasks(tasks);
            writer.StartMessage((byte)GameDataTypes.RpcFlag);
            writer.WritePacked(player.NetId);
            writer.Write((byte)RpcCalls.SetTasks);
            writer.WriteBytesAndSize(tasks);
            writer.EndMessage();
        }

        public void QueueSetColor(PlayerControl source, byte color)
        {
            if (IsGlobal || AmTarget)
            {
                source.SetColor(color);
                if (AmTarget) return;
            }

            writer.StartMessage((byte)GameDataTypes.RpcFlag);
            writer.WritePacked(source.NetId);
            writer.Write((byte)RpcCalls.SetColor);
            writer.Write(source.Data.NetId);
            writer.Write(color);
            writer.EndMessage();
        }

        public void QueueSendChat(PlayerControl source, string text)
        {
            HudManager.Instance.Chat.AddChat(source, text, false);
            writer.StartMessage((byte)GameDataTypes.RpcFlag);
            writer.WritePacked(source.NetId);
            writer.Write((byte)RpcCalls.SendChat);
            writer.Write(text);
            writer.EndMessage();
        }

        public void FinishBatch()
        {
            writer.EndMessage();
            AmongUsClient.Instance.SendOrDisconnect(writer);
            writer.Recycle();
        }
    }

    public static void RpcVersion()
    {
        if (!States.ShouldSendModRpc || PlayerControl.LocalPlayer == null) return;
        var version = MultiModePlugin.PackVersion(MMPuLRGUI.mmpulverHueLast, States.mmpulverX, States.mmpulverY, States.mmpulverZ);

        MessageWriter writer = AmongUsClient.Instance.StartRpcImmediately(PlayerControl.LocalPlayer.NetId, 111, SendOption.Reliable);
        writer.Write(version);
        writer.Write(true);
        AmongUsClient.Instance.FinishRpcImmediately(writer);

        MultiModePlugin.playerVersions.Add(PlayerControl.LocalPlayer.PlayerId, version);
    }


    public static void RpcGM()
    {
        if (!States.ShouldSendModRpc || PlayerControl.LocalPlayer == null) return;
        MessageWriter writer = AmongUsClient.Instance.StartRpcImmediately(PlayerControl.LocalPlayer.NetId, 112, SendOption.Reliable);
        writer.Write(States.GameModeTab);
        AmongUsClient.Instance.FinishRpcImmediately(writer);
    }

    public static IGameOptions CreateCloneOptions(IGameOptions options)
    {
        var factory = GameManager.Instance.LogicOptions.gameOptionsFactory;

        byte[] byteArray = factory.ToBytes(options, AprilFoolsMode.IsAprilFoolsModeToggledOn);

        return factory.FromBytes(byteArray);
    }

    public static void SendPrivateOptions(IGameOptions options, int targetClientId)
    {
        MessageWriter writer = MessageWriter.Get(SendOption.Reliable);

        int logicIndex = FindLogicOptionsIndex();
        if (logicIndex == -1) return;

        writer.StartMessage((byte)logicIndex);

        var factory = GameManager.Instance.LogicOptions.gameOptionsFactory;
        writer.WriteBytesAndSize(factory.ToBytes(options, AprilFoolsMode.IsAprilFoolsModeToggledOn));
        writer.EndMessage();

        SendDataFlag(GameManager.Instance.NetId, writer, targetClientId);
    }

    private static int FindLogicOptionsIndex()
    {
        for (int i = 0; i < GameManager.Instance.LogicComponents.Count; i++)
        {
            var component = GameManager.Instance.LogicComponents[i];
            if (component.GetType() == typeof(LogicOptions))
            {
                return i;
            }
        }
        return -1;
    }

    public static void SendDataFlag(uint netId, MessageWriter msg, int targetClientId = -1)
    {
        MessageWriter writer = MessageWriter.Get(SendOption.Reliable);

        if (targetClientId == -1)
        {
            writer.StartMessage(Tags.GameData);
            writer.Write(AmongUsClient.Instance.GameId);
        }
        else
        {
            writer.StartMessage(Tags.GameDataTo);
            writer.Write(AmongUsClient.Instance.GameId);
            writer.WritePacked(targetClientId);
        }

        writer.StartMessage((byte)GameDataTypes.DataFlag);
        writer.WritePacked(netId);
        writer.Write(msg, false);
        writer.EndMessage();

        writer.EndMessage();
        AmongUsClient.Instance.SendOrDisconnect(writer);
        writer.Recycle();
    }

    public static void ResetAllPlayersToLobbySettings()
    {
        try
        {
            if (GameManager.Instance == null || GameManager.Instance.LogicOptions == null) return;

            IGameOptions normalOptions = MultiModePlugin.SavedLobbyOptionsBackup ?? GameManager.Instance?.LogicOptions?.currentGameOptions;

            if (PlayerControl.AllPlayerControls == null) return;

            foreach (var player in PlayerControl.AllPlayerControls)
            {
                if (player == null || player.Data == null) continue;

                SendPrivateOptions(normalOptions, player.OwnerId);
            }

            UnityEngine.Debug.Log("[MMPuL Reforged] All players successfully reset to original lobby options.");
        }
        catch (Exception e)
        {
            UnityEngine.Debug.Log("[MMPuL Reforged] Reset Error: " + e.Message);
        }
    }
}

