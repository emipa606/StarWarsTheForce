using HarmonyLib;
using UnityEngine;
using Verse;

namespace SWSaber;

[HarmonyPatch(typeof(PawnRenderUtility), nameof(PawnRenderUtility.DrawEquipmentAiming))]
internal static class ActivatableEffectDrawPatch
{
    [HarmonyPostfix]
    private static void Postfix(Thing eq, Vector3 drawLoc, float aimAngle)
    {
        var comp = eq?.TryGetComp<CompActivatableEffect>();
        if (comp == null || !comp.IsActive())
        {
            return;
        }

        WeaponDrawing.DrawEquipmentGraphic(eq, comp.Graphic, drawLoc, aimAngle, true);
    }
}