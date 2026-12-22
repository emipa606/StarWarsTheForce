using System.Collections.Generic;
using HarmonyLib;
using RimWorld;
using SWFactions;
using UnityEngine;
using Verse;

namespace StarWarsShared.Weapons.Factions;

[HarmonyPatch(typeof(Thing), nameof(Thing.TakeDamage))]
internal static class DeflectionDamageDispatch
{
    [HarmonyPrefix]
    private static void Prefix(Thing __instance, ref DamageInfo dinfo)
    {
        HarmonyWeaponDeflection.InterceptProjectileDamage(__instance, ref dinfo);
    }
}

[HarmonyPatch(typeof(PawnRenderUtility), nameof(PawnRenderUtility.DrawEquipmentAiming))]
internal static class WeaponRenderingDispatch
{
    [HarmonyPrefix]
    private static bool Prefix(Thing eq, Vector3 drawLoc, float aimAngle)
    {
        return HarmonyOversizedWeaponRendering.DrawEquipmentAiming(eq, drawLoc, aimAngle);
    }

    [HarmonyPostfix]
    private static void Postfix(Thing eq, Vector3 drawLoc, float aimAngle)
    {
        HarmonyWeaponDeflection.AnimateDeflection(eq, drawLoc, aimAngle);
    }
}

[HarmonyPatch(typeof(Pawn_EquipmentTracker), nameof(Pawn_EquipmentTracker.GetGizmos))]
internal static class SlotGizmoDispatch
{
    [HarmonyPostfix]
    private static void Postfix(Pawn_EquipmentTracker __instance, ref IEnumerable<Gizmo> __result)
    {
        HarmonyVibroWeaponSlots.AddEquippedSlotGizmos(__instance, ref __result);
    }
}

[HarmonyPatch(typeof(StatWorker), nameof(StatWorker.GetValue), typeof(Thing), typeof(bool), typeof(int))]
internal static class SlotStatDispatch
{
    [HarmonyPostfix]
    private static void Postfix(ref float __result, Thing thing, StatDef ___stat)
    {
        HarmonyVibroWeaponSlots.AddSlottedStatOffset(ref __result, thing, ___stat);
    }
}

[HarmonyPatch(typeof(StatWorker), nameof(StatWorker.StatOffsetFromGear))]
internal static class SlotGearDispatch
{
    [HarmonyPostfix]
    private static void Postfix(ref float __result, Thing gear, StatDef stat)
    {
        HarmonyVibroWeaponSlots.AddSlottedGearOffset(ref __result, gear, stat);
    }
}

[HarmonyPatch(typeof(Verb_MeleeAttackDamage), "DamageInfosToApply")]
internal static class SlotDamageDispatch
{
    [HarmonyPostfix]
    private static void Postfix(Verb_MeleeAttack __instance, ref IEnumerable<DamageInfo> __result,
        LocalTargetInfo target)
    {
        HarmonyVibroWeaponSlots.ApplySlottedDamageType(__instance, ref __result, target);
    }
}