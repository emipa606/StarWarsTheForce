using System.Collections.Generic;
using Verse;

namespace SWSaber;

public class SlotLoadableDef : ThingDef
{
    public readonly List<ThingDef> slottableThingDefs = [];
    public bool doesChangeColor;
    public bool doesChangeStats;
}