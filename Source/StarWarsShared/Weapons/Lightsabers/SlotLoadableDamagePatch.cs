using System.Collections.Generic;
using HarmonyLib;
using RimWorld;
using UnityEngine;
using Verse;

namespace SWSaber;

[HarmonyPatch(typeof(Verb_MeleeAttackDamage), "DamageInfosToApply")]
internal static class SlotLoadableDamagePatch
{
    [HarmonyPostfix]
    private static void Postfix(Verb_MeleeAttack __instance, LocalTargetInfo target,
        ref IEnumerable<DamageInfo> __result)
    {
        var equipment = __instance.EquipmentSource;
        var pawn = __instance.CasterPawn;
        if (equipment?.TryGetComp<CompSlotLoadable>() is not { } comp || pawn == null)
        {
            return;
        }

        var bonus = comp.Slots.FirstOrDefault(slot => slot.Def?.doesChangeStats == true &&
                                                      slot.SlotOccupant?.TryGetComp<CompSlottedBonus>()?.Props
                                                          .damageDef != null)
            ?.SlotOccupant?.TryGetComp<CompSlottedBonus>();
        if (bonus?.Props.damageDef == null)
        {
            return;
        }

        var damage = __instance.verbProps.AdjustedMeleeDamageAmount(__instance, pawn);
        damage = Mathf.Max(1f, Rand.Range(damage * 0.8f, damage * 1.2f));
        var damageInfo = new DamageInfo(bonus.Props.damageDef, damage, bonus.Props.armorPenetration, -1f, pawn,
            weapon: equipment.def);
        damageInfo.SetBodyRegion(BodyPartHeight.Undefined, BodyPartDepth.Outside);
        damageInfo.SetWeaponBodyPartGroup(__instance.verbProps.AdjustedLinkedBodyPartsGroup(__instance.tool));
        damageInfo.SetAngle((target.Cell - pawn.Position).ToVector3());
        __result = [damageInfo];
    }
}