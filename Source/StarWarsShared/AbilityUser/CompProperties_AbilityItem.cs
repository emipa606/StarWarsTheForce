using System;
using System.Collections.Generic;
using Verse;

namespace StarWarsShared.AbilityUser;

public class CompProperties_AbilityItem : CompProperties
{
    public List<AbilityDef> Abilities = [];

    public Type AbilityUserClass;

    public CompProperties_AbilityItem()
    {
        compClass = typeof(CompAbilityItem);
        AbilityUserClass = typeof(GenericCompAbilityUser); // default
    }
}