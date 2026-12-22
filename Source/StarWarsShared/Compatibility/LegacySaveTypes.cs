using System;
using System.Xml;
using HarmonyLib;
using StarWarsShared.AbilityUser;
using StarWarsShared.Weapons;
using SWFactions;
using Verse;
using Verse.AI;
using JobDriver_GatherSlotItem = SWSaber.JobDriver_GatherSlotItem;

namespace StarWarsShared.Compatibility;

[HarmonyPatch(typeof(BackCompatibility), nameof(BackCompatibility.GetBackCompatibleType))]
public static class LegacySaveTypes
{
    public static Type Resolve(Type baseType, string providedClassName)
    {
        if (baseType == null || string.IsNullOrEmpty(providedClassName))
        {
            return null;
        }

        var name = providedClassName.Split(',')[0].Trim();
        Type replacement;
        switch (name)
        {
            case "CompSlotLoadable.SlotLoadable" when typeof(SlotLoadable).IsAssignableFrom(baseType):
                replacement = typeof(SlotLoadable);
                break;
            case "CompSlotLoadable.SlotLoadable" when typeof(SWSaber.SlotLoadable).IsAssignableFrom(baseType):
                replacement = typeof(SWSaber.SlotLoadable);
                break;
            case "CompSlotLoadable.SlotLoadable":
                return null;
            case "CompSlotLoadable.JobDriver_GatherSlotItem":
                replacement = typeof(JobDriver_GatherSlotItem);
                break;
            case "CompDeflector.JobDriver_CastDeflectVerb":
                replacement = typeof(JobDriver_CastDeflectVerb);
                break;
            default:
            {
                if (!name.StartsWith("AbilityUser.", StringComparison.Ordinal) &&
                    !name.StartsWith("AbilityUserAI.", StringComparison.Ordinal))
                {
                    return null;
                }

                replacement = typeof(LegacySaveTypes).Assembly.GetType("StarWarsShared." + name);
                break;
            }
        }

        return replacement != null && baseType.IsAssignableFrom(replacement) ? replacement : null;
    }

    public static bool Prefix(Type baseType, string providedClassName, XmlNode node, ref Type __result)
    {
        var replacement = Resolve(baseType, providedClassName);
        var name = providedClassName?.Split(',')[0].Trim();
        if (replacement == null && name == "CompSlotLoadable.SlotLoadable")
        {
            var def = DefDatabase<ThingDef>.GetNamedSilentFail(node?["def"]?.InnerText ?? "");
            replacement = def switch
            {
                SlotLoadableDef => typeof(SlotLoadable), SWSaber.SlotLoadableDef => typeof(SWSaber.SlotLoadable),
                _ => null
            };

            if (replacement != null && !baseType.IsAssignableFrom(replacement))
            {
                replacement = null;
            }
        }

        if (replacement == null)
        {
            return true;
        }

        if (typeof(JobDriver).IsAssignableFrom(replacement) && GenTypes.GetTypeInAnyAssembly(name) != null)
        {
            var tracker = Scribe.loader?.curParent as Pawn_JobTracker;
            var pawn = tracker == null
                ? null
                : (Pawn)AccessTools.Field(typeof(Pawn_JobTracker), "pawn").GetValue(tracker);
            if (tracker?.curJob?.def?.defName?.StartsWith("StarWars_", StringComparison.Ordinal) != true &&
                tracker?.curJob?.def?.defName != "SWFactions_GatherSlotItem" &&
                !LoadedWeaponJobs.HasSlots(pawn))
            {
                return true;
            }
        }

        __result = replacement;
        return false;
    }
}

[HarmonyPatch(typeof(BackCompatibility), nameof(BackCompatibility.BackCompatibleDefName))]
public static class LegacyAbilityJobDefs
{
    public static string ReplacementName(string name)
    {
        return name switch
        {
            "CastAbilitySelf" => "StarWars_CastAbilitySelf",
            "CastAbilityVerb" => "StarWars_CastAbilityVerb",
            "CastDeflectVerb" => "StarWars_WeaponCastDeflectVerb",
            "GatherSlotItem" => DefDatabase<JobDef>.GetNamedSilentFail("StarWars_SaberGatherSlotItem") != null
                ? "StarWars_SaberGatherSlotItem"
                : "SWFactions_GatherSlotItem",
            _ => null
        };
    }

    public static bool Prefix(Type defType, string defName, ref string __result)
    {
        if (defType != typeof(JobDef))
        {
            return true;
        }

        var replacement = ReplacementName(defName);
        if (replacement == null || DefDatabase<JobDef>.GetNamedSilentFail(defName) != null ||
            DefDatabase<JobDef>.GetNamedSilentFail(replacement) == null)
        {
            return true;
        }

        __result = replacement;
        return false;
    }
}

[HarmonyPatch(typeof(Job), nameof(Job.ExposeData))]
public static class LoadedAbilityJobs
{
    public static void Postfix(Job __instance)
    {
        if (Scribe.mode != LoadSaveMode.ResolvingCrossRefs && Scribe.mode != LoadSaveMode.PostLoadInit)
        {
            return;
        }

        if (__instance.verbToUse is not Verb_UseAbility)
        {
            return;
        }

        var replacement = LegacyAbilityJobDefs.ReplacementName(__instance.def?.defName);
        if (replacement != null)
        {
            __instance.def = DefDatabase<JobDef>.GetNamed(replacement);
        }
    }
}