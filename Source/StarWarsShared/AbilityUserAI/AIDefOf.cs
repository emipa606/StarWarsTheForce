using RimWorld;

/*
 * Author: ChJees
 * Created: 2017-09-24
 */

namespace StarWarsShared.AbilityUserAI;

/// <summary>
///     Convenience class for getting Defs for AI.
/// </summary>
[DefOf]
public static class AIDefOf
{
    //public static JobDef CastAbilityVerbAI;

    /// <summary>
    ///     AI version of AbilityDefOf.CastAbilitySelf.
    /// </summary>
    //public static JobDef CastAbilitySelfAI;
    static AIDefOf()
    {
        DefOfHelper.EnsureInitializedInCtor(typeof(AIDefOf));
    }
}