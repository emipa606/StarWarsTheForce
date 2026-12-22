using Verse;

namespace SWSaber;

public class Verb_Deflected : Verb_Shoot
{
    public bool lastShotReflected;

    public override bool CanHitTargetFrom(IntVec3 root, LocalTargetInfo targ)
    {
        return lastShotReflected || base.CanHitTargetFrom(root, targ);
    }

    protected override bool TryCastShot()
    {
        if (!lastShotReflected)
        {
            return base.TryCastShot();
        }

        if (currentTarget.HasThing && currentTarget.Thing.Map != caster.Map)
        {
            return false;
        }

        var projectile = (Projectile)GenSpawn.Spawn(verbProps.defaultProjectile, caster.Position, caster.Map);
        projectile.Launch(caster, currentTarget, currentTarget, ProjectileHitFlags.IntendedTarget,
            preventFriendlyFire, EquipmentSource);
        return true;
    }
}