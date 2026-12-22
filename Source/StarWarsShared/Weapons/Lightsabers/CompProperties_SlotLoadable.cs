using System.Collections.Generic;
using Verse;

namespace SWSaber;

public class CompProperties_SlotLoadable : CompProperties
{
    public readonly bool gizmosOnEquip = true;
    public List<SlotLoadableDef> slots = [];

    protected CompProperties_SlotLoadable()
    {
        compClass = typeof(CompSlotLoadable);
    }
}