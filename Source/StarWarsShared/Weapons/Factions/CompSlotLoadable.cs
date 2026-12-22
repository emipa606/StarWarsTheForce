using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

namespace SWFactions;

public class CompSlotLoadable : ThingComp
{
    private bool gathering;
    private bool initialized;
    private List<SlotLoadable> slots = [];

    public CompProperties_SlotLoadable Props => (CompProperties_SlotLoadable)props;
    public List<SlotLoadable> Slots => slots;
    private Pawn Wielder => (parent.ParentHolder as Pawn_EquipmentTracker)?.pawn;
    private Map SlotMap => Wielder?.Map ?? parent.Map;

    public override void PostPostMake()
    {
        base.PostPostMake();
        InitializeSlots();
    }

    public override void PostExposeData()
    {
        base.PostExposeData();
        var legacy = Scribe.mode == LoadSaveMode.LoadingVars &&
                     Scribe.loader.curXmlParent[nameof(initialized)] == null &&
                     Scribe.loader.curXmlParent["isInitialized"] != null;
        Scribe_Values.Look(ref initialized, legacy ? "isInitialized" : nameof(initialized));
        var legacyGathering = Scribe.mode == LoadSaveMode.LoadingVars &&
                              Scribe.loader.curXmlParent[nameof(gathering)] == null &&
                              Scribe.loader.curXmlParent["isGathering"] != null;
        Scribe_Values.Look(ref gathering, legacyGathering ? "isGathering" : nameof(gathering));
        Scribe_Collections.Look(ref slots, nameof(slots), LookMode.Deep);
        slots ??= [];
    }

    public override void CompTick()
    {
        base.CompTick();
        if (!initialized)
        {
            InitializeSlots();
        }
    }

    private void InitializeSlots()
    {
        if (initialized)
        {
            return;
        }

        initialized = true;
        foreach (var slotDef in Props.slots)
        {
            slots.Add(new SlotLoadable(slotDef, parent));
        }
    }

    public bool TryLoadSlot(Thing item)
    {
        var slot = slots.FirstOrDefault(candidate => candidate.IsEmpty() && candidate.CanLoad(item.def)) ??
                   slots.FirstOrDefault(candidate => candidate.CanLoad(item.def));

        var loaded = slot != null && slot.TryLoadSlot(item, true);
        if (loaded)
        {
            gathering = false;
        }

        return loaded;
    }

    private void CancelGathering()
    {
        var pawn = Wielder;
        if (pawn?.CurJob?.def == DefDatabase<JobDef>.GetNamed("SWFactions_GatherSlotItem"))
        {
            pawn?.jobs.StopAll();
        }

        gathering = false;
    }

    private void GiveLoadJob(Thing item)
    {
        var pawn = Wielder;
        if (pawn == null || pawn.Drafted)
        {
            if (pawn != null)
            {
                Messages.Message("SWFactions_CannotLoadWhileDrafted".Translate(), MessageTypeDefOf.RejectInput);
            }

            return;
        }

        gathering = true;
        var job = JobMaker.MakeJob(DefDatabase<JobDef>.GetNamed("SWFactions_GatherSlotItem"), item);
        job.count = 1;
        pawn.jobs.TryTakeOrderedJob(job);
    }

    private void ShowSlotMenu(SlotLoadable slot)
    {
        var options = new List<FloatMenuOption>();
        var map = SlotMap;
        var pawn = Wielder;
        var occupant = slot.SlotOccupant;
        if (occupant == null && !gathering && map != null && pawn != null)
        {
            foreach (var itemDef in slot.SlottableThingDefs)
            {
                var item = map.listerThings.ThingsOfDef(itemDef)
                    .FirstOrDefault(candidate => map.reservationManager.CanReserve(pawn, candidate));
                if (item != null)
                {
                    options.Add(new FloatMenuOption("Load".Translate() + " " + item.Label, () => GiveLoadJob(item)));
                }
            }

            if (options.Count == 0)
            {
                options.Add(new FloatMenuOption("SWFactions_NoCompatibleItems".Translate(), () => { }));
            }
        }
        else if (occupant != null)
        {
            options.Add(new FloatMenuOption("Unload".Translate() + " " + occupant.Label, () => slot.TryEmptySlot()));
        }

        Find.WindowStack.Add(new FloatMenu(options));
    }

    public IEnumerable<Gizmo> EquippedGizmos()
    {
        if (gathering)
        {
            yield return new Command_Action
            {
                defaultLabel = "Designator_Cancel".Translate(),
                defaultDesc = "Designator_CancelDesc".Translate(),
                icon = ContentFinder<Texture2D>.Get("UI/Designators/Cancel"),
                action = CancelGathering
            };
        }

        foreach (var slot in slots)
        {
            yield return new Command_Action
            {
                defaultLabel = slot.Label,
                defaultDesc = slot.SlotOccupant?.LabelCap ?? slot.DescriptionFlavor,
                icon = slot.SlotOccupant?.def.uiIcon ?? Command.BGTex,
                defaultIconColor = slot.SlotOccupant?.def.graphic.Color ?? Color.white,
                action = () => ShowSlotMenu(slot)
            };
        }
    }

    public override IEnumerable<Gizmo> CompGetGizmosExtra()
    {
        foreach (var gizmo in base.CompGetGizmosExtra())
        {
            yield return gizmo;
        }

        if (Props.gizmosOnEquip)
        {
            yield break;
        }

        foreach (var gizmo in EquippedGizmos())
        {
            yield return gizmo;
        }
    }
}