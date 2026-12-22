using UnityEngine;
using Verse;

namespace SWFactions;

internal static class HarmonyOversizedWeaponRendering
{
    internal static bool DrawEquipmentAiming(Thing eq, Vector3 drawLoc, float aimAngle)
    {
        if (eq.TryGetComp<CompOversizedWeapon>() == null)
        {
            return true;
        }

        if (eq.TryGetComp<CompDeflector>()?.IsAnimatingNow == true)
        {
            return false;
        }

        var flip = false;
        var angle = aimAngle - 90f;
        switch (aimAngle)
        {
            case > 20f and < 160f:
                angle += eq.def.equippedAngleOffset;
                break;
            case > 200f and < 340f:
                flip = true;
                angle -= 180f + eq.def.equippedAngleOffset;
                break;
            default:
                angle += eq.def.equippedAngleOffset;
                break;
        }

        angle %= 360f;
        var graphic = eq.Graphic is Graphic_StackCount stackGraphic
            ? stackGraphic.SubGraphicForStackCount(1, eq.def).MatSingle
            : eq.Graphic.MatSingle;
        var size = new Vector3(eq.def.graphicData.drawSize.x, 1f, eq.def.graphicData.drawSize.y);
        var matrix = Matrix4x4.TRS(drawLoc, Quaternion.AngleAxis(angle, Vector3.up), size);
        Graphics.DrawMesh(flip ? MeshPool.plane10Flip : MeshPool.plane10, matrix, graphic, 0);
        return false;
    }
}