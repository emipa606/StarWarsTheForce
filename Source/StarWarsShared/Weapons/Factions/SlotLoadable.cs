using System.Collections.Generic;
using System.Linq;
using Verse;

namespace SWFactions;

public class SlotLoadable : Thing, IThingHolder
{
    private ThingOwner<Thing> contents;
    private bool legacyContents;
    private Thing owner;
    private List<ThingDef> slottableThingDefs;

    public SlotLoadable()
    {
    }

    public SlotLoadable(SlotLoadableDef slotDef, Thing slotOwner)
    {
        def = slotDef;
        owner = slotOwner;
        contents = new ThingOwner<Thing>(this, false);
        ThingIDMaker.GiveIDTo(this);
    }

    public SlotLoadableDef SlotDef => (SlotLoadableDef)def;
    public Thing SlotOccupant => contents?.FirstOrDefault();
    public List<ThingDef> SlottableThingDefs => slottableThingDefs ?? SlotDef.slottableThingDefs ?? [];

    public ThingOwner GetDirectlyHeldThings()
    {
        return contents;
    }

    public void GetChildHolders(List<IThingHolder> outChildren)
    {
        ThingOwnerUtility.AppendThingHoldersFromThings(outChildren, contents);
    }

    public bool IsEmpty()
    {
        return SlotOccupant == null;
    }

    public bool CanLoad(ThingDef itemDef)
    {
        return SlottableThingDefs.Contains(itemDef);
    }

    public override void ExposeData()
    {
        base.ExposeData();
        Scribe_References.Look(ref owner, "owner");
        if (Scribe.mode == LoadSaveMode.LoadingVars)
        {
            legacyContents = Scribe.loader.curXmlParent["contents"] == null &&
                             Scribe.loader.curXmlParent["slot"] != null;
        }

        Scribe_Deep.Look(ref contents, legacyContents && Scribe.mode != LoadSaveMode.Saving ? "slot" : "contents",
            this);
        Scribe_Collections.Look(ref slottableThingDefs, nameof(slottableThingDefs), LookMode.Def);
        contents ??= new ThingOwner<Thing>(this, false);
    }

    public bool TryLoadSlot(Thing item, bool replace)
    {
        if (item == null || item.Destroyed || item.stackCount < 1 || !CanLoad(item.def) ||
            !replace && !IsEmpty() || !TryEmptySlot())
        {
            return false;
        }

        return contents.TryAdd(item.SplitOff(1));
    }

    public bool TryEmptySlot()
    {
        if (contents.NullOrEmpty())
        {
            return true;
        }

        var map = GetMap();
        return map != null && contents.TryDropAll(GetPosition(), map, ThingPlaceMode.Near);
    }

    private Map GetMap()
    {
        return (owner?.ParentHolder as Pawn_EquipmentTracker)?.pawn.Map ?? owner?.Map;
    }

    private IntVec3 GetPosition()
    {
        return (owner?.ParentHolder as Pawn_EquipmentTracker)?.pawn.Position ?? owner?.Position ?? IntVec3.Invalid;
    }
}