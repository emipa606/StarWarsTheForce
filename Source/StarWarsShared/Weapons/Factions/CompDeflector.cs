using RimWorld;
using UnityEngine;
using Verse;
using Verse.AI;

namespace SWFactions;

public class CompDeflector : ThingComp
{
    private int animationDeflectionTicks = -1;

    private CompProperties_Deflector Props => (CompProperties_Deflector)props;
    private Pawn Wielder => (parent.ParentHolder as Pawn_EquipmentTracker)?.pawn;
    public bool IsAnimatingNow => animationDeflectionTicks >= 0;
    public int AnimationDeflectionTicks => animationDeflectionTicks;

    public void AnimationTick()
    {
        animationDeflectionTicks -= 20;
    }

    public override void PostExposeData()
    {
        base.PostExposeData();
        Scribe_Values.Look(ref animationDeflectionTicks, nameof(animationDeflectionTicks), -1);
    }

    public float GetDeflectionChance()
    {
        var pawn = Wielder;
        var chance = Props.baseDeflectChance;
        if (pawn == null)
        {
            return Mathf.Clamp01(chance);
        }

        if (Props.useSkillInCalc && Props.deflectSkill != null)
        {
            var skillLevel = pawn.skills?.GetSkill(Props.deflectSkill)?.Level ?? 0;
            chance += skillLevel * Props.deflectRatePerSkillPoint;
        }

        if (Props.useManipulationInCalc && pawn.health.capacities.CapableOf(PawnCapacityDefOf.Manipulation))
        {
            chance *= pawn.health.capacities.GetLevel(PawnCapacityDefOf.Manipulation);
        }

        return Mathf.Clamp01(chance);
    }

    public bool TryDeflect(ref DamageInfo damage)
    {
        if (damage.Weapon == null || damage.Weapon.IsMeleeWeapon || damage.WeaponBodyPartGroup != null)
        {
            return false;
        }

        if (damage.Def == DamageDefOf.Bomb || damage.Def == DamageDefOf.Flame || damage.Def.isExplosive)
        {
            return false;
        }

        if (Rand.Range(1, 100) > (int)(GetDeflectionChance() * 100f))
        {
            return false;
        }

        var attacker = damage.Instigator as Pawn;
        var wielder = Wielder;
        if (attacker != null && wielder is { Dead: false } && Props.DeflectVerb?.defaultProjectile != null)
        {
            var deflectVerb = new Verb_Deflected
            {
                caster = wielder,
                verbProps = new VerbProperties
                {
                    hasStandardCommand = Props.DeflectVerb.hasStandardCommand,
                    defaultProjectile = Props.DeflectVerb.defaultProjectile,
                    range = Props.DeflectVerb.range,
                    muzzleFlashScale = Props.DeflectVerb.muzzleFlashScale,
                    warmupTime = 0f,
                    defaultCooldownTime = 0f,
                    soundCast = Props.deflectSound
                },
                verbTracker = wielder.VerbTracker
            };
            var job = JobMaker.MakeJob(DefDatabase<JobDef>.GetNamed("StarWars_WeaponCastDeflectVerb"));
            job.playerForced = true;
            job.locomotionUrgency = LocomotionUrgency.Sprint;
            job.targetA = attacker;
            job.verbToUse = deflectVerb;
            job.killIncappedTarget = attacker.Downed;
            wielder.jobs.TryTakeOrderedJob(job);
            animationDeflectionTicks = 1200;
        }

        damage.SetAmount(0f);
        return true;
    }

    public override void PostPreApplyDamage(ref DamageInfo dinfo, out bool absorbed)
    {
        absorbed = TryDeflect(ref dinfo);
    }
}