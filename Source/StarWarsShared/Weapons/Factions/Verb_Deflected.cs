using Verse;

namespace SWFactions;

public class Verb_Deflected : Verb_Shoot
{
    protected override bool TryCastShot()
    {
        if (!TryFindShootLineFromTo(caster.Position, currentTarget, out var shootLine))
        {
            return false;
        }

        var projectile = (Projectile)GenSpawn.Spawn(verbProps.defaultProjectile, shootLine.Source, caster.Map);
        projectile.Launch(caster, currentTarget, currentTarget, ProjectileHitFlags.IntendedTarget,
            preventFriendlyFire, EquipmentSource);
        return true;
    }
}