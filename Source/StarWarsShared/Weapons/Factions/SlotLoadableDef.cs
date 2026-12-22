using System.Collections.Generic;
using Verse;

namespace SWFactions;

public class SlotLoadableDef : ThingDef
{
    public bool doesChangeStats;
    public List<ThingDef> slottableThingDefs;
}