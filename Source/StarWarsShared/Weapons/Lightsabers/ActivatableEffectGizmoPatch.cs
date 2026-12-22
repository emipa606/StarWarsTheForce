using System.Collections.Generic;
using System.Linq;
using HarmonyLib;
using RimWorld;
using Verse;

namespace SWSaber;

[HarmonyPatch(typeof(Pawn_EquipmentTracker), nameof(Pawn_EquipmentTracker.GetGizmos))]
internal static class ActivatableEffectGizmoPatch
{
    [HarmonyPostfix]
    private static void Postfix(Pawn_EquipmentTracker __instance, ref IEnumerable<Gizmo> __result)
    {
        var comp = __instance.Primary?.TryGetComp<CompActivatableEffect>();
        if (comp == null)
        {
            return;
        }

        if (__instance.pawn.Faction == Faction.OfPlayer)
        {
            if (comp.GizmosOnEquip)
            {
                __result = __result.Concat(comp.EquippedGizmos());
            }
        }
        else if (!comp.IsActive())
        {
            comp.TryActivate();
        }
    }
}