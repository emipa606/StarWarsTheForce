using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

namespace SWSaber;

public class SlotLoadable : Thing, IThingHolder
{
    private Thing owner;
    private ThingOwner<Thing> slot;
    private List<ThingDef> slottableThingDefs;

    public SlotLoadable()
    {
    }

    public SlotLoadable(SlotLoadableDef slotDef, Thing newOwner)
    {
        def = slotDef;
        owner = newOwner;
        slottableThingDefs = slotDef.slottableThingDefs;
        ThingIDMaker.GiveIDTo(this);
        slot = new ThingOwner<Thing>(this, false);
    }

    public SlotLoadableDef Def => def as SlotLoadableDef;
    private CompSlotLoadable ParentComp => owner?.TryGetComp<CompSlotLoadable>();
    private Pawn Holder => ParentComp?.GetPawn is { Spawned: true } pawn ? pawn : null;
    private Map ParentMap => Holder?.Map ?? owner?.Map;
    private IntVec3 ParentLoc => Holder?.Position ?? owner?.Position ?? IntVec3.Invalid;
    public List<ThingDef> SlottableTypes => slottableThingDefs ??= Def?.slottableThingDefs ?? [];
    public ThingOwner Slot => slot;

    public Thing SlotOccupant
    {
        get => slot.NullOrEmpty() ? null : slot[0];
        private set
        {
            slot.Clear();
            if (value.holdingOwner != null)
            {
                var taken = value.holdingOwner.Take(value, 1);
                value.DeSpawn();
                slot.TryAdd(taken);
            }
            else
            {
                slot.TryAdd(value);
            }
        }
    }

    public ThingOwner GetDirectlyHeldThings()
    {
        return slot;
    }

    public void GetChildHolders(List<IThingHolder> outChildren)
    {
        ThingOwnerUtility.AppendThingHoldersFromThings(outChildren, GetDirectlyHeldThings());
    }

    public bool IsEmpty()
    {
        return SlotOccupant == null;
    }

    public bool CanLoad(ThingDef thingDef)
    {
        return SlottableTypes.Contains(thingDef);
    }

    public Texture2D SlotIcon()
    {
        return SlotOccupant?.def.uiIcon;
    }

    public Color SlotColor()
    {
        return SlotOccupant?.def.graphic.Color ?? Color.white;
    }

    public bool TryLoadSlot(Thing thingToLoad, bool emptyIfFilled = false)
    {
        if (SlotOccupant != null && !emptyIfFilled)
        {
            Messages.Message("ExceptionSlotAlreadyFilled".Translate(owner.Label), MessageTypeDefOf.RejectInput);
            return false;
        }

        if (thingToLoad == null || thingToLoad.Destroyed || thingToLoad.stackCount < 1 ||
            !CanLoad(thingToLoad.def) || !TryEmptySlot())
        {
            return false;
        }

        SlotOccupant = thingToLoad.SplitOff(1);
        if (Def?.doesChangeColor == true)
        {
            owner.Notify_ColorChanged();
        }

        return true;
    }

    public bool TryEmptySlot()
    {
        return SlotOccupant == null || slot.TryDropAll(ParentLoc, ParentMap, ThingPlaceMode.Near);
    }

    public override void ExposeData()
    {
        base.ExposeData();
        if (Scribe.mode == LoadSaveMode.Saving && thingIDNumber == -1)
        {
            ThingIDMaker.GiveIDTo(this);
        }

        Scribe_Deep.Look(ref slot, nameof(slot), this);
        Scribe_References.Look(ref owner, nameof(owner));
        Scribe_Collections.Look(ref slottableThingDefs, nameof(slottableThingDefs), LookMode.Def);
        slot ??= new ThingOwner<Thing>(this, false);
    }

    public Map GetMap()
    {
        return ParentMap;
    }

    public IntVec3 GetPosition()
    {
        return ParentLoc;
    }

    public ThingOwner GetInnerContainer()
    {
        return slot;
    }
}