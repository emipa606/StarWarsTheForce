using HarmonyLib;
using RimWorld;
using Verse;

namespace SWSaber;

[HarmonyPatch(typeof(Thing), nameof(Thing.TakeDamage))]
internal static class DeflectorDamagePatch
{
    [HarmonyPrefix]
    private static void Prefix(Thing __instance, ref DamageInfo dinfo)
    {
        if (dinfo.Amount <= 0f || __instance is not Pawn pawn || dinfo.Def == DamageDefOf.Bomb ||
            dinfo.Def == DamageDefOf.Flame || dinfo.Def.isExplosive)
        {
            return;
        }

        foreach (var equipment in pawn.equipment?.AllEquipmentListForReading ?? [])
        {
            var deflector = equipment.TryGetComp<CompDeflector>();
            if (deflector == null)
            {
                continue;
            }

            if (dinfo.Weapon?.IsMeleeWeapon == true)
            {
                if (!deflector.TrySpecialMeleeBlock())
                {
                    continue;
                }

                dinfo.SetAmount(0f);
                return;
            }

            deflector.PostPreApplyDamage(ref dinfo, out var absorbed);
            if (!absorbed)
            {
                continue;
            }

            deflector.AnimationDeflectionTicks = 1200;
            dinfo.SetAmount(0f);
            return;
        }
    }
}