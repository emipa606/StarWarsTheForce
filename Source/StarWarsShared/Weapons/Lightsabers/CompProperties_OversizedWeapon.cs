using UnityEngine;
using Verse;

namespace SWSaber;

public class CompProperties_OversizedWeapon : CompProperties
{
    public Vector3 eastOffset;
    public Vector3 westOffset;

    public CompProperties_OversizedWeapon()
    {
        compClass = typeof(CompOversizedWeapon);
    }

    public Vector3 OffsetFromRotation(Rot4 rotation)
    {
        if (rotation == Rot4.East)
        {
            return eastOffset;
        }

        return rotation == Rot4.West ? westOffset : Vector3.zero;
    }
}