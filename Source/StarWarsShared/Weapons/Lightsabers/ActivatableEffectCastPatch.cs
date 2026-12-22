using System;
using System.Reflection;
using HarmonyLib;
using RimWorld;
using Verse;

namespace SWSaber;

[HarmonyPatch]
internal static class ActivatableEffectCastPatch
{
    private static MethodBase TargetMethod()
    {
        return AccessTools.Method(typeof(Verb), nameof(Verb.TryStartCastOn),
        [
            typeof(LocalTargetInfo), typeof(LocalTargetInfo), typeof(bool), typeof(bool), typeof(bool), typeof(bool)
        ]);
    }

    [HarmonyPrefix]
    private static bool Prefix(ref bool __result, Verb __instance)
    {
        if (__instance.caster is not Pawn { Spawned: true } pawn ||
            pawn.equipment?.Primary is not { } weapon ||
            weapon.TryGetComp<CompActivatableEffect>() is not { } comp)
        {
            return true;
        }

        try
        {
            if (__instance.EquipmentSource != weapon)
            {
                return true;
            }
        }
        catch (Exception exception)
        {
            Log.ErrorOnce($"Verb.TryStartCastOn EquipmentSource threw an exception: {exception}",
                __instance.GetUniqueLoadID().GetHashCode());
        }

        if (comp.IsActive() || comp.TryActivate())
        {
            return true;
        }

        if (Find.TickManager.TicksGame % GenTicks.TickRareInterval == 0)
        {
            Messages.Message("DeactivatedWarning".Translate(pawn.Label), MessageTypeDefOf.RejectInput);
        }

        __result = false;
        return false;
    }
}