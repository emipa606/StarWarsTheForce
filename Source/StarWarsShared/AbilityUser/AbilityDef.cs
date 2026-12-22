using System;
using System.Text;
using UnityEngine;
using Verse;
using Verse.AI;

namespace StarWarsShared.AbilityUser;

public class AbilityDef : Def
{
    public VerbProperties_Ability MainVerb;
    public PassiveEffectProperties PassiveProps;
    public Type abilityClass = typeof(PawnAbility);

    [Unsaved] public Texture2D uiIcon = BaseContent.BadTex;

    public string uiIconPath;

    public override void PostLoad()
    {
        base.PostLoad();
        LongEventHandler.ExecuteWhenFinished(() =>
        {
            if (!uiIconPath.NullOrEmpty())
            {
                uiIcon = ContentFinder<Texture2D>.Get(uiIconPath);
            }
            //else if (DrawMatSingle != null && DrawMatSingle != BaseContent.BadMat)
            //    uiIcon = (Texture2D)DrawMatSingle.mainTexture;
        });
    }

    public Job GetJob(AbilityTargetCategory cat, LocalTargetInfo target)
    {
        return JobMaker.MakeJob(cat switch
        {
            AbilityTargetCategory.TargetSelf => AbilityDefOf.CastAbilitySelf,
            _ => AbilityDefOf.CastAbilityVerb
        }, target);
    }

    public virtual string GetDescription()
    {
        var coolDesc = GetBasics();
        var AoEDesc = GetAoEDesc();
        //var postDesc = PostAbilityVerbDesc();
        var desc = new StringBuilder();
        desc.AppendLine(description);
        if (coolDesc.Length != 0)
        {
            desc.AppendLine(coolDesc);
        }

        if (AoEDesc.Length != 0)
        {
            desc.AppendLine(AoEDesc);
        }

        //if (postDesc.Length != 0) desc.AppendLine(postDesc);
        return desc.ToString();
    }

    public virtual string GetAoEDesc()
    {
        var def = MainVerb;

        if (def?.TargetAoEProperties == null)
        {
            return "";
        }

        var s = new StringBuilder();
        s.AppendLine(StringsToTranslate.AU_AoEProperties);
        if (def.TargetAoEProperties.targetClass == typeof(Pawn))
        {
            s.AppendLine("\t" + StringsToTranslate.AU_TargetClass + StringsToTranslate.AU_TargetClass);
        }
        else
        {
            s.AppendLine("\t" + StringsToTranslate.AU_TargetClass +
                         def.TargetAoEProperties.targetClass.ToString().CapitalizeFirst());
        }

        s.AppendLine("\t" + "Range".Translate() + ": " + def.TargetAoEProperties.range);
        s.AppendLine("\t" + StringsToTranslate.AU_TargetClass + def.TargetAoEProperties.friendlyFire);
        s.AppendLine("\t" + StringsToTranslate.AU_AoEMaxTargets + def.TargetAoEProperties.maxTargets);
        if (def.TargetAoEProperties.startsFromCaster)
        {
            s.AppendLine("\t" + StringsToTranslate.AU_AoEStartsFromCaster);
        }

        return s.ToString();
    }

    public string GetBasics()
    {
        var def = MainVerb;
        if (def == null)
        {
            return "";
        }

        var s = new StringBuilder();
        s.AppendLine(StringsToTranslate.AU_Cooldown + def.SecondsToRecharge.ToString("N0") + " " +
                     "SecondsLower".Translate());
        s.AppendLine(StringsToTranslate.AU_Type + def.AbilityTargetCategory switch
        {
            AbilityTargetCategory.TargetAoE => StringsToTranslate.AU_TargetAoE,
            AbilityTargetCategory.TargetSelf => StringsToTranslate.AU_TargetSelf,
            AbilityTargetCategory.TargetThing => StringsToTranslate.AU_TargetThing,
            AbilityTargetCategory.TargetLocation => StringsToTranslate.AU_TargetLocation,
            _ => throw new NotImplementedException()
        });
        if (def.tooltipShowProjectileDamage)
        {
            if (def.defaultProjectile?.projectile != null)
            {
                if (def.defaultProjectile.projectile.GetDamageAmount(null) > 0)
                {
                    s.AppendLine("Damage".Translate() + ": " +
                                 def.defaultProjectile.projectile.GetDamageAmount(null));
                    s.AppendLine("Damage".Translate() + " " + StringsToTranslate.AU_Type +
                                 def.defaultProjectile.projectile.damageDef.LabelCap);
                }
            }
        }

        if (def.tooltipShowExtraDamages)
        {
            if (def.extraDamages != null)
            {
                switch (def.extraDamages.Count)
                {
                    case 1:
                        s.AppendLine(StringsToTranslate.AU_Extra + " " + "Damage".Translate() + ": " +
                                     def.extraDamages[0].damage);
                        s.AppendLine(StringsToTranslate.AU_Extra + " " + "Damage".Translate() + " " +
                                     StringsToTranslate.AU_Type + def.extraDamages[0].damageDef.LabelCap);
                        break;
                    case > 1:
                    {
                        s.AppendLine(StringsToTranslate.AU_Extra + " " + "Damage".Translate() + ": ");
                        foreach (var extraDam in def.extraDamages)
                        {
                            s.AppendLine("\t" + StringsToTranslate.AU_Extra + " " + "Damage".Translate() + " " +
                                         StringsToTranslate.AU_Type + extraDam.damageDef.LabelCap);
                            s.AppendLine("\t" + StringsToTranslate.AU_Extra + " " + "Damage".Translate() + ": " +
                                         extraDam.damage);
                        }

                        break;
                    }
                }
            }
        }

        if (def.tooltipShowMentalStatesToApply)
        {
            if (def.mentalStatesToApply != null)
            {
                switch (def.mentalStatesToApply.Count)
                {
                    case 1:
                        s.AppendLine(StringsToTranslate.AU_MentalStateChance + ": " +
                                     def.mentalStatesToApply[0].mentalStateDef.LabelCap + " " +
                                     def.mentalStatesToApply[0].applyChance.ToStringPercent());
                        break;
                    case > 1:
                    {
                        s.AppendLine(StringsToTranslate.AU_MentalStateChance);
                        foreach (var mentalState in def.mentalStatesToApply)
                        {
                            s.AppendLine("\t" + mentalState.mentalStateDef.LabelCap + " " +
                                         mentalState.applyChance.ToStringPercent());
                        }

                        break;
                    }
                }
            }
        }

        if (!def.tooltipShowHediffsToApply)
        {
            return s.ToString();
        }

        if (def.hediffsToApply != null)
        {
            switch (def.hediffsToApply.Count)
            {
                case 1:
                    s.AppendLine(StringsToTranslate.AU_EffectChance + def.hediffsToApply[0].hediffDef.LabelCap +
                                 " " + def.hediffsToApply[0].applyChance.ToStringPercent());
                    break;
                case > 1:
                {
                    s.AppendLine(StringsToTranslate.AU_EffectChance);
                    foreach (var hediff in def.hediffsToApply)
                    {
                        float duration = 0;
                        if (hediff.hediffDef.comps != null)
                        {
                            if (hediff.hediffDef.HasComp(typeof(HediffComp_Disappears)))
                            {
                                var intDuration =
                                    ((HediffCompProperties_Disappears)hediff.hediffDef.CompPropsFor(
                                        typeof(HediffComp_Disappears))).disappearsAfterTicks.max;
                                duration = intDuration.TicksToSeconds();
                            }
                        }

                        if (duration == 0)
                        {
                            s.AppendLine("\t" + hediff.hediffDef.LabelCap + " " +
                                         hediff.applyChance.ToStringPercent());
                        }
                        else
                        {
                            s.AppendLine("\t" + hediff.hediffDef.LabelCap + " " +
                                         hediff.applyChance.ToStringPercent() + " " + duration + " " +
                                         "SecondsToLower".Translate());
                        }
                    }

                    break;
                }
            }
        }

        if (def.burstShotCount > 1)
        {
            s.AppendLine(StringsToTranslate.AU_BurstShotCount + " " + def.burstShotCount);
        }

        return s.ToString();
    }
}