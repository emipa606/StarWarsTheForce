using System.Collections.Generic;
using Verse;

namespace SWFactions;

public class CompProperties_SlotLoadable : CompProperties
{
    public readonly bool gizmosOnEquip = true;
    public List<SlotLoadableDef> slots = [];

    public CompProperties_SlotLoadable()
    {
        compClass = typeof(CompSlotLoadable);
    }
}