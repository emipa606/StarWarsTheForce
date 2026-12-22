using HarmonyLib;
using RimWorld;
using Verse;

namespace SWSaber;

[HarmonyPatch(typeof(Pawn_DraftController), nameof(Pawn_DraftController.Drafted), MethodType.Setter)]
internal static class ActivatableEffectDraftPatch
{
    [HarmonyPostfix]
    private static void Postfix(Pawn_DraftController __instance, bool value)
    {
        var comp = __instance.pawn?.equipment?.Primary?.TryGetComp<CompActivatableEffect>();
        if (comp?.Props.autoActivateOnDraft != true)
        {
            return;
        }

        if (value && !comp.IsActive())
        {
            comp.TryActivate();
        }
        else if (comp.IsActive())
        {
            comp.TryDeactivate();
        }
    }
}