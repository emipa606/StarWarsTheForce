using UnityEngine;
using Verse;

namespace SWFactions;

internal static class HarmonyWeaponDeflection
{
    internal static bool InterceptProjectileDamage(Thing __instance, ref DamageInfo dinfo)
    {
        if (dinfo.Amount > 0f && __instance is Pawn pawn &&
            pawn.equipment?.Primary?.TryGetComp<CompDeflector>() is { } deflector)
        {
            deflector.TryDeflect(ref dinfo);
        }

        return true;
    }

    internal static void AnimateDeflection(Thing eq, Vector3 drawLoc, float aimAngle)
    {
        var deflector = eq.TryGetComp<CompDeflector>();
        if (deflector is not { IsAnimatingNow: true })
        {
            return;
        }

        if (!Find.TickManager.Paused)
        {
            deflector.AnimationTick();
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

        if (deflector.IsAnimatingNow)
        {
            angle += (flip ? -1f : 1f) * (deflector.AnimationDeflectionTicks + 1) / 2f;
        }

        angle %= 360f;
        var graphic = eq.Graphic is Graphic_StackCount stackGraphic
            ? stackGraphic.SubGraphicForStackCount(1, eq.def).MatSingle
            : eq.Graphic.MatSingle;
        var size = new Vector3(eq.def.graphicData.drawSize.x, 1f, eq.def.graphicData.drawSize.y);
        var matrix = Matrix4x4.TRS(drawLoc, Quaternion.AngleAxis(angle, Vector3.up), size);
        Graphics.DrawMesh(flip ? MeshPool.plane10Flip : MeshPool.plane10, matrix, graphic, 0);
    }
}