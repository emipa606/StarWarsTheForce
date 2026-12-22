using System;
using System.Collections.Generic;
using System.Linq;
using HarmonyLib;
using Verse;

namespace StarWarsShared.AbilityUser;

// Registers each class that inherits from CompAbilityUser so their callbacks are called.
// Also provides CompAbilityUser/CompAbilityItem access utility methods.
public static class AbilityUserUtility
{
    // Compatibility note: Must remain a public list in case other mods are accessing it.
    public static readonly List<Type> abilityUserChildren = typeof(CompAbilityUser).AllSubclassesNonAbstract().ToList();

    private static readonly AccessTools.FieldRef<ThingWithComps, List<ThingComp>> compsField =
        AccessTools.FieldRefAccess<ThingWithComps, List<ThingComp>>("comps");

    public static bool TransformPawn(Pawn p)
    {
        ref var compsRef = ref compsField(p);
        compsRef ??= [];
        var comps = compsRef;
        var compCount = comps.Count; // used in ContainsType to avoid iterating over just-added comps
        foreach (var abilityUserType in abilityUserChildren)
        {
            // Avoid adding the same comp type if the pawn already has it (e.g. defined in XML).
            if (ContainsType(comps, compCount, abilityUserType))
            {
                continue;
            }

            // This code used to do a TryTransformPawn check, but since there is no good way to create triggers when
            // specific events occur to add the CompAbilityUser to a Pawn, this just adds them (and always returns true),
            // and CompAbilityUser's CompTick calls TryTransformPawn until it succeeds (and calls CompAbilityUser.Initialize()).
            var thingComp = (ThingComp)Activator.CreateInstance(abilityUserType);
            thingComp?.parent = p;
            comps.Add(thingComp);
            // Always initialize with null CompProperties, since no XML def (and no way to determine the exact type anyway).
            thingComp?.Initialize(null);
            //Log.Message($"AbilityUserUtility.TransformPawn({p}): added comp {thingComp}");
        }

        return true;

        static bool ContainsType(List<ThingComp> comps, int compCount, Type compClass)
        {
            for (var i = 0; i < compCount; i++)
            {
                if (comps[i].GetType() == compClass)
                {
                    return true;
                }
            }

            return false;
        }
    }

    extension(ThingWithComps thing)
    {
        // Avoiding ThingWithComps.GetComp<T> and implementing a specific non-generic version of it here.
        // That method is slow because the `isinst` instruction with generic type arg operands is very slow,
        // while `isinst` instruction against non-generic type operand like used below is fast.
        [Obsolete("This isn't safe to use when there are multiple CompAbilityUsers - " +
                  "use HasCompAbilityUser or GetCompAbilityUsers or GetExactCompAbilityUser instead")]
        public CompAbilityUser GetCompAbilityUser()
        {
            var comps = thing.AllComps;
            for (int i = 0, count = comps.Count; i < count; i++)
            {
                if (comps[i] is CompAbilityUser comp)
                {
                    return comp;
                }
            }

            return null;
        }

        public bool HasCompAbilityUser()
        {
            var comps = thing.AllComps;
            for (int i = 0, count = comps.Count; i < count; i++)
            {
                if (comps[i] is CompAbilityUser)
                {
                    return true;
                }
            }

            return false;
        }

        public IEnumerable<CompAbilityUser> GetCompAbilityUsers()
        {
            var comps = thing.AllComps;
            for (int i = 0, count = comps.Count; i < count; i++)
            {
                if (comps[i] is CompAbilityUser comp)
                {
                    yield return comp;
                }
            }
        }

        public CompAbilityUser GetExactCompAbilityUser(Type compClass)
        {
            var comps = thing.AllComps;
            for (int i = 0, count = comps.Count; i < count; i++)
            {
                var comp = comps[i];
                if (comp.GetType() == compClass)
                {
                    return comp as CompAbilityUser;
                }
            }

            return null;
        }

        public IEnumerable<CompAbilityItem> GetCompAbilityItems()
        {
            var comps = thing.AllComps;
            for (int i = 0, count = comps.Count; i < count; i++)
            {
                if (comps[i] is CompAbilityItem comp)
                {
                    yield return comp;
                }
            }
        }
    }

    // ThingWithComps.GetComps<T> is also slow for the same reason, so implementing a specific non-generic version of it here.
}