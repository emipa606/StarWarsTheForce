using HarmonyLib;
using RimWorld;
using Verse;

namespace SWSaber;

[HarmonyPatch(typeof(Verb_MeleeAttack), "SoundHitBuilding")]
internal static class ExtraSoundHitBuildingPatch
{
    [HarmonyPostfix]
    private static void Postfix(Verb_MeleeAttack __instance, ref SoundDef __result)
    {
        if (__instance.CasterPawn?.equipment?.Primary?.TryGetComp<CompExtraSounds>()?.Props.soundHitBuilding is
            { } sound)
        {
            __result = sound;
        }
    }
}