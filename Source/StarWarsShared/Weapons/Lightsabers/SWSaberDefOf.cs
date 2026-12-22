using Verse;

namespace SWSaber;

public static class SWSaberDefOf
{
    public static JobDef GatherSlotItem;
    public static JobDef CastDeflectVerb;

    static SWSaberDefOf()
    {
        GatherSlotItem = DefDatabase<JobDef>.GetNamedSilentFail("StarWars_SaberGatherSlotItem");
        CastDeflectVerb = DefDatabase<JobDef>.GetNamedSilentFail("StarWars_WeaponCastDeflectVerb");
    }
}