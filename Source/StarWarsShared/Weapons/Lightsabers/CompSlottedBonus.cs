using System.Collections.Generic;
using RimWorld;
using Verse;

namespace SWSaber;

public class CompSlottedBonus : ThingComp
{
    public CompProperties_SlottedBonus Props => (CompProperties_SlottedBonus)props;

    public override float GetStatOffset(StatDef stat)
    {
        return Props.statModifiers?.GetStatOffsetFromList(stat) ?? 0f;
    }

    public override IEnumerable<StatDrawEntry> SpecialDisplayStats()
    {
        if (Props.damageDef != null)
        {
            yield return new StatDrawEntry(StatCategoryDefOf.Weapon, "DamageType".Translate(), Props.damageDef.LabelCap,
                "DamageType".Translate(), 99);
        }

        if (Props.statModifiers == null)
        {
            yield break;
        }

        var request = StatRequest.For(parent);
        foreach (var modifier in Props.statModifiers)
        {
            yield return new StatDrawEntry(StatCategoryDefOf.Weapon, modifier.stat,
                modifier.stat.Worker.GetValue(request), request, ToStringNumberSense.Offset);
        }
    }
}