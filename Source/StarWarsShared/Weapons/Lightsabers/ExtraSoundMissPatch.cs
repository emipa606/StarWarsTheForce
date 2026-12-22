using HarmonyLib;
using RimWorld;
using Verse;

namespace SWSaber;

[HarmonyPatch(typeof(Verb_MeleeAttack), "SoundMiss")]
internal static class ExtraSoundMissPatch
{
    [HarmonyPostfix]
    private static void Postfix(Verb_MeleeAttack __instance, ref SoundDef __result)
    {
        if (__instance.CasterPawn?.equipment?.Primary?.TryGetComp<CompExtraSounds>()?.Props.soundMiss is { } sound)
        {
            __result = sound;
        }
    }
}