using HarmonyLib;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.AI;

namespace SWSaber;

public class CompDeflector : ThingComp
{
    public enum AccuracyRoll
    {
        CritialFailure,
        Failure,
        Success,
        CriticalSuccess
    }

    private static readonly AccessTools.FieldRef<VerbProperties, float> ForcedMissRadius =
        AccessTools.FieldRefAccess<VerbProperties, float>("forcedMissRadius");

    private int animationDeflectionTicks = -1;

    private CompEquippable compEquippable;
    private Verb_Deflected deflectVerb;
    public AccuracyRoll lastAccuracyRoll = AccuracyRoll.Failure;
    public bool lastShotReflected;

    public CompProperties_Deflector Props => (CompProperties_Deflector)props;
    public Pawn GetPawn => compEquippable?.PrimaryVerb?.CasterPawn;

    public int AnimationDeflectionTicks
    {
        get => animationDeflectionTicks;
        set => animationDeflectionTicks = value;
    }

    public bool IsAnimatingNow => animationDeflectionTicks >= 0;

    public float DeflectionChance
    {
        get
        {
            var pawn = GetPawn;
            var chance = Props.baseDeflectChance;
            if (pawn == null)
            {
                return Mathf.Clamp01(chance);
            }

            if (Props.useSkillInCalc && Props.deflectSkill != null)
            {
                chance += (pawn.skills?.GetSkill(Props.deflectSkill)?.Level ?? 0) * Props.deflectRatePerSkillPoint;
            }

            chance = DeflectionChance_InFix(chance);
            if (Props.useManipulationInCalc && pawn.health.capacities.CapableOf(PawnCapacityDefOf.Manipulation))
            {
                chance *= pawn.health.capacities.GetLevel(PawnCapacityDefOf.Manipulation);
            }

            return Mathf.Clamp01(chance);
        }
    }

    public override void PostPostMake()
    {
        base.PostPostMake();
        compEquippable = parent.TryGetComp<CompEquippable>();
    }

    public override void PostExposeData()
    {
        base.PostExposeData();
        Scribe_Values.Look(ref animationDeflectionTicks, nameof(animationDeflectionTicks), -1);
        if (Scribe.mode == LoadSaveMode.LoadingVars)
        {
            compEquippable = parent.TryGetComp<CompEquippable>();
        }
    }

    public virtual float DeflectionChance_InFix(float chance)
    {
        return chance;
    }

    public virtual void ReflectionAccuracy_InFix(ref int modifier, ref int difficulty)
    {
    }

    public virtual bool TrySpecialMeleeBlock()
    {
        return false;
    }

    public virtual Verb CopyAndReturnNewVerb_PostFix(Verb newVerb)
    {
        return newVerb;
    }

    public virtual Pawn ResolveDeflectionTarget(Pawn defaultTarget = null)
    {
        if (lastAccuracyRoll != AccuracyRoll.CritialFailure)
        {
            return defaultTarget;
        }

        var pawn = GetPawn;
        if (GenClosest.ClosestThingReachable(pawn.Position, pawn.Map,
                ThingRequest.ForGroup(ThingRequestGroup.Pawn), PathEndMode.InteractionCell,
                TraverseParms.For(pawn), 9999f,
                thing => thing is Pawn candidate && candidate != pawn) is not Pawn closest)
        {
            return defaultTarget;
        }

        return closest == defaultTarget ? pawn : closest;
    }

    public override void PostPreApplyDamage(ref DamageInfo dinfo, out bool absorbed)
    {
        absorbed = false;
        if (dinfo.Weapon == null || dinfo.Weapon.IsMeleeWeapon || dinfo.WeaponBodyPartGroup != null)
        {
            return;
        }

        if (parent.TryGetComp<CompActivatableEffect>() is { } effect && !effect.IsActive())
        {
            return;
        }

        if (!Rand.Chance(DeflectionChance))
        {
            lastShotReflected = false;
            return;
        }

        GiveDeflectJob(dinfo);
        absorbed = true;
    }

    private void GiveDeflectJob(DamageInfo damageInfo)
    {
        if (damageInfo.Instigator is not Pawn attacker || GetPawn is not { Dead: false } pawn)
        {
            return;
        }

        var attackingVerb = attacker.equipment?.PrimaryEq?.PrimaryVerb;
        if (attackingVerb == null)
        {
            return;
        }

        var verb = CreateDeflectVerb(attackingVerb);
        verb = (Verb_Deflected)ConfigureReflection(verb);
        verb.lastShotReflected = lastShotReflected;
        verb.verbTracker = pawn.VerbTracker;
        var target = ResolveDeflectionTarget(attacker);
        if (lastAccuracyRoll == AccuracyRoll.CritialFailure && target == attacker)
        {
            pawn.TakeDamage(new DamageInfo(damageInfo.Def, damageInfo.Amount));
            return;
        }

        var job = JobMaker.MakeJob(SWSaberDefOf.CastDeflectVerb, target);
        job.playerForced = true;
        job.locomotionUrgency = LocomotionUrgency.Sprint;
        job.verbToUse = verb;
        job.killIncappedTarget = target.Downed;
        pawn.jobs.TryTakeOrderedJob(job);
    }

    private Verb_Deflected CreateDeflectVerb(Verb source = null)
    {
        deflectVerb ??= new Verb_Deflected { caster = GetPawn };
        var sourceProps = source?.verbProps ?? Props.DeflectVerb;
        deflectVerb.verbProps = new VerbProperties
        {
            hasStandardCommand = sourceProps.hasStandardCommand,
            defaultProjectile = sourceProps.defaultProjectile,
            range = sourceProps.range,
            muzzleFlashScale = sourceProps.muzzleFlashScale,
            warmupTime = 0f,
            defaultCooldownTime = 0f,
            soundCast = Props.deflectSound
        };
        return (Verb_Deflected)CopyAndReturnNewVerb_PostFix(deflectVerb);
    }

    private Verb ConfigureReflection(Verb verb)
    {
        lastShotReflected = false;
        if (!Props.canReflect)
        {
            return verb;
        }

        var modifier = 0;
        var difficulty = 80;
        if (Props.reflectSkill != null)
        {
            modifier =
                (int)(Props.reflectRatePerSkillPoint * (GetPawn.skills?.GetSkill(Props.reflectSkill)?.Level ?? 0));
        }

        ReflectionAccuracy_InFix(ref modifier, ref difficulty);
        var roll = Rand.RangeInclusive(1, 100) + modifier;
        lastAccuracyRoll = roll >= 90 ? AccuracyRoll.CriticalSuccess :
            roll > difficulty ? AccuracyRoll.Success :
            roll <= 30 ? AccuracyRoll.CritialFailure : AccuracyRoll.Failure;
        lastShotReflected = lastAccuracyRoll != AccuracyRoll.Failure;

        var verbProperties = verb.verbProps;
        if (lastShotReflected)
        {
            verbProperties.accuracyLong = 999f;
            verbProperties.accuracyMedium = 999f;
            verbProperties.accuracyShort = 999f;
        }
        else
        {
            verbProperties.accuracyLong = 0f;
            verbProperties.accuracyMedium = 0f;
            verbProperties.accuracyShort = 0f;
            ForcedMissRadius(verbProperties) = 50f;
        }

        return verb;
    }
}