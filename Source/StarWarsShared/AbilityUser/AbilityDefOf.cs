using RimWorld;
using Verse;

namespace StarWarsShared.AbilityUser;

[DefOf]
public static class AbilityDefOf
{
    [MayRequire("Mlie.StarWarsTheForce")] [DefAlias("StarWars_CastAbilitySelf")]
    public static JobDef CastAbilitySelf;

    [MayRequire("Mlie.StarWarsTheForce")] [DefAlias("StarWars_CastAbilityVerb")]
    public static JobDef CastAbilityVerb;

    static AbilityDefOf()
    {
        DefOfHelper.EnsureInitializedInCtor(typeof(AbilityDefOf));
    }
}