using System.Collections.Generic;
using System.Linq;
using RimWorld;
using Verse;

namespace SWFactions;

internal static class HarmonyVibroWeaponSlots
{
    internal static void AddEquippedSlotGizmos(Pawn_EquipmentTracker __instance, ref IEnumerable<Gizmo> __result)
    {
        var comp = __instance.Primary?.TryGetComp<CompSlotLoadable>();
        if (__instance.pawn.Faction == Faction.OfPlayer && comp?.Props.gizmosOnEquip == true)
        {
            __result = __result.Concat(comp.EquippedGizmos());
        }
    }

    internal static void AddSlottedStatOffset(ref float __result, Thing thing, StatDef ___stat)
    {
        __result += GetStatOffset(thing, ___stat);
    }

    internal static void AddSlottedGearOffset(ref float __result, Thing gear, StatDef stat)
    {
        __result += GetStatOffset(gear, stat);
    }

    private static float GetStatOffset(Thing thing, StatDef stat)
    {
        var result = 0f;
        var comp = thing.TryGetComp<CompSlotLoadable>();
        if (comp == null)
        {
            return result;
        }

        foreach (var slot in comp.Slots)
        {
            if (!slot.SlotDef.doesChangeStats || slot.SlotOccupant?.TryGetComp<CompSlottedBonus>() is not { } bonus)
            {
                continue;
            }

            result += bonus.GetStatOffset(stat);
        }

        return result;
    }

    internal static void ApplySlottedDamageType(Verb_MeleeAttack __instance, ref IEnumerable<DamageInfo> __result,
        LocalTargetInfo target)
    {
        var weapon = __instance.EquipmentSource;
        var pawn = __instance.CasterPawn;
        if (weapon == null || pawn == null || weapon.TryGetComp<CompSlotLoadable>() is not { } comp)
        {
            return;
        }

        foreach (var slot in comp.Slots)
        {
            if (!slot.SlotDef.doesChangeStats || slot.SlotOccupant?.TryGetComp<CompSlottedBonus>() is not
                    { Props.damageDef: { } damageDef } bonus)
            {
                continue;
            }

            var amount = __instance.verbProps.AdjustedMeleeDamageAmount(__instance, pawn);
            amount = Rand.Range(amount * 0.8f, amount * 1.2f);
            if (amount < 1f)
            {
                amount = 1f;
                damageDef = DamageDefOf.Blunt;
            }

            var damage = new DamageInfo(damageDef, amount, bonus.Props.armorPenetration, -1f, pawn, weapon: weapon.def);
            damage.SetBodyRegion(BodyPartHeight.Undefined, BodyPartDepth.Outside);
            damage.SetWeaponBodyPartGroup(__instance.verbProps.AdjustedLinkedBodyPartsGroup(__instance.tool));
            damage.SetWeaponHediff(__instance.HediffCompSource?.Def);
            damage.SetAngle((target.Thing.Position - pawn.Position).ToVector3());
            __result = [damage];
            return;
        }
    }
}