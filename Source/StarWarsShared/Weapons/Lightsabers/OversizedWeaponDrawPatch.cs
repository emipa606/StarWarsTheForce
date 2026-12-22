using HarmonyLib;
using UnityEngine;
using Verse;

namespace SWSaber;

[HarmonyPatch(typeof(PawnRenderUtility), nameof(PawnRenderUtility.DrawEquipmentAiming))]
internal static class OversizedWeaponDrawPatch
{
    [HarmonyPrefix]
    private static bool Prefix(Thing eq, Vector3 drawLoc, float aimAngle)
    {
        if (eq?.TryGetComp<CompOversizedWeapon>() == null)
        {
            return true;
        }

        WeaponDrawing.DrawEquipmentGraphic(eq, eq.Graphic, drawLoc, aimAngle, true);
        return false;
    }
}