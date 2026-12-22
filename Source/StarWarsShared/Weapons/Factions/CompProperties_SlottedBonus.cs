using System.Collections.Generic;
using RimWorld;
using Verse;

namespace SWFactions;

public class CompProperties_SlottedBonus : CompProperties
{
    public float armorPenetration;
    public DamageDef damageDef;
    public List<StatModifier> statModifiers;

    public CompProperties_SlottedBonus()
    {
        compClass = typeof(CompSlottedBonus);
    }
}