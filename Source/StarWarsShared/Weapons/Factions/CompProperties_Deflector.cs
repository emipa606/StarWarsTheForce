using RimWorld;
using Verse;

namespace SWFactions;

public class CompProperties_Deflector : CompProperties
{
    public readonly float baseDeflectChance = 0.3f;
    public readonly float deflectRatePerSkillPoint = 0.015f;
    public VerbProperties DeflectVerb;
    public SkillDef deflectSkill;
    public SoundDef deflectSound;
    public bool useManipulationInCalc;
    public bool useSkillInCalc;

    public CompProperties_Deflector()
    {
        compClass = typeof(CompDeflector);
    }
}