using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

namespace SWSaber;

public class CompProperties_Deflector : CompProperties
{
    public readonly float baseDeflectChance = 0.3f;
    public readonly float deflectRatePerSkillPoint = 0.015f;
    public readonly float reflectRatePerSkillPoint = 3f;
    public VerbProperties DeflectVerb;
    public bool canReflect;
    public SkillDef deflectSkill;
    public SoundDef deflectSound;
    public SkillDef reflectSkill;
    public bool useManipulationInCalc;
    public bool useSkillInCalc;

    public CompProperties_Deflector()
    {
        compClass = typeof(CompDeflector);
    }

    public override IEnumerable<StatDrawEntry> SpecialDisplayStats(StatRequest req)
    {
        yield return new StatDrawEntry(StatCategoryDefOf.Weapon, "DeflectChance".Translate(),
            Mathf.Clamp01(baseDeflectChance + (useSkillInCalc ? deflectRatePerSkillPoint * 20f : 0f)).ToStringPercent(),
            "DeflectChanceEx".Translate(), 0);
    }
}