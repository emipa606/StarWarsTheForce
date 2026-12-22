using HarmonyLib;
using RimWorld;
using Verse;

namespace SWSaber;

[HarmonyPatch(typeof(StatWorker), nameof(StatWorker.GetValue), typeof(Thing), typeof(bool), typeof(int))]
internal static class SlotLoadableStatValuePatch
{
    [HarmonyPostfix]
    private static void Postfix(Thing thing, StatDef ___stat, ref float __result)
    {
        __result += SlotLoadableUtility.StatOffset(thing, ___stat);
    }
}