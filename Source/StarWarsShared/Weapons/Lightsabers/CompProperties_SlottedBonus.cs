using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

namespace SWSaber;

public class CompProperties_SlottedBonus : CompProperties
{
    public float armorPenetration;
    public Color color = Color.white;
    public DamageDef damageDef;
    public SlotBonusProps_DefensiveHealChance defensiveHealChance;
    public List<StatModifier> statModifiers;

    public CompProperties_SlottedBonus()
    {
        compClass = typeof(CompSlottedBonus);
    }

    public override void ResolveReferences(ThingDef parentDef)
    {
        base.ResolveReferences(parentDef);
        if (defensiveHealChance is { woundLimit: <= 0 })
        {
            defensiveHealChance.woundLimit = int.MaxValue;
        }
    }

    public override IEnumerable<string> ConfigErrors(ThingDef parentDef)
    {
        foreach (var error in base.ConfigErrors(parentDef))
        {
            yield return error;
        }

        if (statModifiers == null)
        {
            yield break;
        }

        for (var index = 0; index < statModifiers.Count; index++)
        {
            if (statModifiers[index]?.stat == null)
            {
                yield return $"{nameof(statModifiers)}[{index}] is null or has no stat";
            }
        }
    }
}