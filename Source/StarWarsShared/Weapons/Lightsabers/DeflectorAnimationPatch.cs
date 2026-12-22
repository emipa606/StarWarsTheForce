using HarmonyLib;
using Verse;

namespace SWSaber;

[HarmonyPatch(typeof(PawnRenderUtility), nameof(PawnRenderUtility.DrawEquipmentAiming))]
internal static class DeflectorAnimationPatch
{
    [HarmonyPostfix]
    private static void Postfix(Thing eq)
    {
        var deflector = eq?.TryGetComp<CompDeflector>();
        if (deflector?.IsAnimatingNow == true && !Find.TickManager.Paused)
        {
            deflector.AnimationDeflectionTicks -= 20;
        }
    }
}