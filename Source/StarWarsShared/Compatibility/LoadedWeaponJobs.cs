using HarmonyLib;
using SWSaber;
using Verse;
using Verse.AI;

namespace StarWarsShared.Compatibility;

[HarmonyPatch(typeof(Pawn_JobTracker), nameof(Pawn_JobTracker.ExposeData))]
public static class LoadedWeaponJobs
{
    public static bool HasSlots(Pawn pawn)
    {
        return pawn?.equipment?.Primary?.TryGetComp<CompSlotLoadable>() != null ||
               pawn?.equipment?.Primary?.TryGetComp<SWFactions.CompSlotLoadable>() != null;
    }

    public static void Migrate(Job job, Pawn pawn)
    {
        string replacement = null;
        switch (job?.def?.defName)
        {
            case "CastDeflectVerb" when
                job.verbToUse is Verb_Deflected || job.verbToUse is SWFactions.Verb_Deflected:
                replacement = "StarWars_WeaponCastDeflectVerb";
                break;
            case "GatherSlotItem" when HasSlots(pawn):
                replacement = pawn.equipment.Primary.TryGetComp<CompSlotLoadable>() != null
                    ? "StarWars_SaberGatherSlotItem"
                    : "SWFactions_GatherSlotItem";
                break;
        }

        if (replacement != null)
        {
            job.def = DefDatabase<JobDef>.GetNamed(replacement);
        }
    }

    public static void Postfix(Pawn_JobTracker __instance, Pawn ___pawn)
    {
        if (Scribe.mode != LoadSaveMode.ResolvingCrossRefs && Scribe.mode != LoadSaveMode.PostLoadInit)
        {
            return;
        }

        Migrate(__instance.curJob, ___pawn);
        foreach (var queued in __instance.jobQueue)
        {
            Migrate(queued.job, ___pawn);
        }
    }
}