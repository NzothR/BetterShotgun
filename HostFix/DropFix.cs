using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Reflection.Emit;
using BepInEx;
using HarmonyLib;
using Unity.Netcode;

[BepInPlugin("local.sellbodies.dropfix", "SellBodies Drop Fix", "1.0.0")]
[BepInDependency("Entity378.sellbodies")]
public sealed class DropFix : BaseUnityPlugin
{
    private void Awake()
    {
        var owner = AccessTools.TypeByName("SellBodies.Patches.KillEnemyServerRpcPatcher");
        var iterator = owner?.GetNestedTypes(BindingFlags.NonPublic | BindingFlags.Public)
            .SingleOrDefault(t => t.Name.StartsWith("<SpawnNutcrackerBody>", StringComparison.Ordinal));
        var target = iterator?.GetMethod("MoveNext", AccessTools.all);
        if (target == null)
        {
            Logger.LogWarning("SellBodies iterator not found, skipping drop fix.");
            return;
        }
        new Harmony(Info.Metadata.GUID).Patch(target,
            transpiler: new HarmonyMethod(typeof(DropFix), nameof(FilterLookup)));
    }

    // Only change the local search in the death coroutine. Never edit the shared registry.
    private static IEnumerable<CodeInstruction> FilterLookup(IEnumerable<CodeInstruction> instructions)
    {
        var code = instructions.ToList();
        var field = AccessTools.Field(typeof(Item), nameof(Item.itemName));
        var reads = code.Where(i => i.LoadsField(field)).ToList();
        if (reads.Count != 1 || !code.Any(i => i.opcode == OpCodes.Ldstr && Equals(i.operand, "Shotgun")))
        {
            UnityEngine.Debug.LogWarning("[DropFix] Unexpected SellBodies lookup, skipped.");
            return code;
        }
        reads[0].opcode = OpCodes.Call;
        reads[0].operand = AccessTools.Method(typeof(DropFix), nameof(CandidateName));
        UnityEngine.Debug.Log("[DropFix] Installed server drop filter.");
        return code;
    }

    private static string CandidateName(Item item)
    {
        var name = item.itemName;
        if (name != "Shotgun" || !NetworkManager.Singleton || !NetworkManager.Singleton.IsServer)
            return name;
        if (item.spawnPrefab && item.spawnPrefab.GetComponent<ShotgunItem>())
            return name;
        UnityEngine.Debug.Log("[DropFix] Skipped same-name scrap: " + item.name);
        return string.Empty;
    }
}
