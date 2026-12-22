using HarmonyLib;
using RimWorld;
using Verse;

namespace SWSaber;

[HarmonyPatch(typeof(StatWorker), nameof(StatWorker.StatOffsetFromGear))]
internal static class SlotLoadableGearStatPatch
{
    [HarmonyPostfix]
    private static void Postfix(Thing gear, StatDef stat, ref float __result)
    {
        __result += SlotLoadableUtility.StatOffset(gear, stat);
    }
}