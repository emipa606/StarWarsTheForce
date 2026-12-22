using HarmonyLib;
using RimWorld;
using Verse;

namespace SWSaber;

[HarmonyPatch(typeof(Verb_MeleeAttack), "SoundHitPawn")]
internal static class ExtraSoundHitPawnPatch
{
    [HarmonyPostfix]
    private static void Postfix(Verb_MeleeAttack __instance, ref SoundDef __result)
    {
        if (__instance.CasterPawn?.equipment?.Primary?.TryGetComp<CompExtraSounds>()?.Props.soundHitPawn is { } sound)
        {
            __result = sound;
        }
    }
}