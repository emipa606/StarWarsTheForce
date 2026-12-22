using Verse;

namespace SWSaber;

public class CompProperties_ExtraSounds : CompProperties
{
    public SoundDef soundHitBuilding;
    public SoundDef soundHitPawn;
    public SoundDef soundMiss;

    public CompProperties_ExtraSounds()
    {
        compClass = typeof(CompExtraSounds);
    }
}