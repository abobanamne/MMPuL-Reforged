using HarmonyLib;
using mmpul.src.Utils;
using static mmpul.src.MultiModePlugin;

namespace mmpul.src.Patches;

[HarmonyPatch(typeof(NetworkedPlayerInfo), nameof(NetworkedPlayerInfo.RpcSetTasks))]
public static class RpcSetTasksPatch
{
    private static bool ShouldUseSameTasks => States.SameTasks && (States.GameModeTab == 2 || States.GameModeTab == 6 || States.GameModeTab == 8); 

    public static void Prefix(NetworkedPlayerInfo __instance, ref Il2CppInterop.Runtime.InteropTypes.Arrays.Il2CppStructArray<byte> taskTypeIds)
    {
        if (__instance == null || !ShouldUseSameTasks)
            return;

        byte[] saved = savedTasks;

        if (saved != null)
        {
            taskTypeIds = new Il2CppInterop.Runtime.InteropTypes.Arrays.Il2CppStructArray<byte>(saved.Length);

            for (int i = 0; i < saved.Length; i++)
                taskTypeIds[i] = saved[i];
        }
    }

    public static void Postfix(NetworkedPlayerInfo __instance, Il2CppInterop.Runtime.InteropTypes.Arrays.Il2CppStructArray<byte> taskTypeIds)
    {
        if (__instance == null) return;

        if (ShouldUseSameTasks)
        {
            if (savedTasks == null && taskTypeIds != null && taskTypeIds.Length > 0)
            {
                byte[] tasks = new byte[taskTypeIds.Length];

                for (int i = 0; i < taskTypeIds.Length; i++)
                    tasks[i] = taskTypeIds[i];

                savedTasks = (byte[])tasks.Clone();
            }
        }

        if (taskTypeIds == null || taskTypeIds.Length == 0) return;
        if (States.GameModeTab == 3 || States.GameModeTab == 4 || States.GameModeTab == 5)
        {
            CoroutineManager.Instance.CoClearTaskStart(__instance);
        }
    }
}

