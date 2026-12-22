using HarmonyLib;
using Verse;

namespace SWSaber;

[HarmonyPatch(typeof(Pawn), nameof(Pawn.ExitMap))]
internal static class ActivatableEffectExitMapPatch
{
    [HarmonyPrefix]
    private static void Prefix(Pawn __instance)
    {
        var comp = __instance.equipment?.Primary?.TryGetComp<CompActivatableEffect>();
        if (comp?.IsActive() == true)
        {
            comp.TryDeactivate();
        }
    }
}