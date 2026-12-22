using System.Collections.Generic;
using System.Linq;
using HarmonyLib;
using RimWorld;
using Verse;

namespace SWSaber;

[HarmonyPatch(typeof(Pawn_EquipmentTracker), nameof(Pawn_EquipmentTracker.GetGizmos))]
internal static class SlotLoadableGizmoPatch
{
    [HarmonyPostfix]
    private static void Postfix(Pawn_EquipmentTracker __instance, ref IEnumerable<Gizmo> __result)
    {
        var comp = __instance.Primary?.TryGetComp<CompSlotLoadable>();
        if (__instance.pawn.Faction == Faction.OfPlayer && comp?.Props.gizmosOnEquip == true)
        {
            __result = __result.Concat(comp.EquippedGizmos());
        }
    }
}