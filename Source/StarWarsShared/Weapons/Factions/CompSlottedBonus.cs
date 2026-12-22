using RimWorld;
using Verse;

namespace SWFactions;

public class CompSlottedBonus : ThingComp
{
    public CompProperties_SlottedBonus Props => (CompProperties_SlottedBonus)props;

    public new float GetStatOffset(StatDef stat)
    {
        var statOffset = 0f;
        if (Props.statModifiers != null)
        {
            foreach (var modifier in Props.statModifiers)
            {
                if (modifier.stat == stat)
                {
                    statOffset += modifier.value;
                }
            }
        }

        if (stat.parts.NullOrEmpty())
        {
            return statOffset;
        }

        var request = StatRequest.For(parent);
        foreach (var part in stat.parts)
        {
            part.TransformValue(request, ref statOffset);
        }

        return statOffset;
    }
}