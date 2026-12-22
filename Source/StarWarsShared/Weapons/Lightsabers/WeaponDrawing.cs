using UnityEngine;
using Verse;

namespace SWSaber;

internal static class WeaponDrawing
{
    public static void DrawEquipmentGraphic(Thing equipment, Graphic graphic, Vector3 drawLoc, float aimAngle,
        bool applyDeflectionAnimation)
    {
        var wielder = (equipment.ParentHolder as Pawn_EquipmentTracker)?.pawn;
        if (wielder == null)
        {
            return;
        }

        var flip = false;
        var angle = aimAngle - 90f;
        switch (aimAngle)
        {
            case > 20f and < 160f:
                angle += equipment.def.equippedAngleOffset;
                break;
            case > 200f and < 340f:
                flip = true;
                angle -= 180f;
                angle -= equipment.def.equippedAngleOffset;
                break;
            default:
                angle += equipment.def.equippedAngleOffset;
                break;
        }

        var deflector = equipment.TryGetComp<CompDeflector>();
        if (applyDeflectionAnimation && deflector?.IsAnimatingNow == true)
        {
            var animationTicks = deflector.AnimationDeflectionTicks;
            if (animationTicks > 0)
            {
                angle += flip ? -(animationTicks + 1) / 2f : (animationTicks + 1) / 2f;
            }
        }

        angle %= 360f;
        var offset = equipment.TryGetComp<CompOversizedWeapon>()?.Props.OffsetFromRotation(wielder.Rotation) ??
                     Vector3.zero;
        var scale = new Vector3(equipment.def.graphicData.drawSize.x, 1f, equipment.def.graphicData.drawSize.y);
        var matrix = Matrix4x4.TRS(drawLoc + offset, Quaternion.AngleAxis(angle, Vector3.up), scale);
        Graphics.DrawMesh(flip ? MeshPool.plane10Flip : MeshPool.plane10, matrix, graphic.MatSingle, 0);
    }
}