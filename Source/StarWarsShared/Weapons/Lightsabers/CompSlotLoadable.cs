using System.Collections.Generic;
using System.Linq;
using System.Text;
using RimWorld;
using UnityEngine;
using Verse;

namespace SWSaber;

public class CompSlotLoadable : ThingComp
{
    private CompEquippable compEquippable;
    private bool isGathering;
    private bool isInitialized;
    private List<SlotLoadable> slots = [];

    public CompProperties_SlotLoadable Props => (CompProperties_SlotLoadable)props;
    public List<SlotLoadable> Slots => slots;
    public Pawn GetPawn => compEquippable?.PrimaryVerb?.CasterPawn;
    private Map GetMap => parent.Map ?? GetPawn?.Map;

    public override void PostPostMake()
    {
        base.PostPostMake();
        compEquippable = parent.TryGetComp<CompEquippable>();
    }

    public override void PostExposeData()
    {
        base.PostExposeData();
        Scribe_Values.Look(ref isInitialized, nameof(isInitialized));
        Scribe_Values.Look(ref isGathering, nameof(isGathering));
        Scribe_Collections.Look(ref slots, nameof(slots), LookMode.Deep);
        slots ??= [];
        if (Scribe.mode == LoadSaveMode.LoadingVars)
        {
            compEquippable = parent.TryGetComp<CompEquippable>();
        }
    }

    public override void CompTick()
    {
        base.CompTick();
        Initialize();
    }

    public void Initialize()
    {
        if (isInitialized)
        {
            return;
        }

        isInitialized = true;
        foreach (var slotDef in Props.slots)
        {
            slots.Add(new SlotLoadable(slotDef, parent));
        }
    }

    public bool TryLoadSlot(Thing thing)
    {
        isGathering = false;
        var targetSlot = slots.Find(slot => slot.IsEmpty() && slot.CanLoad(thing.def)) ??
                         slots.Find(slot => slot.CanLoad(thing.def));
        return targetSlot?.TryLoadSlot(thing, true) ?? false;
    }

    protected virtual void TryEmptySlot(SlotLoadable slot)
    {
        slot.TryEmptySlot();
    }

    public IEnumerable<Gizmo> EquippedGizmos()
    {
        if (isGathering)
        {
            yield return new Command_Action
            {
                defaultLabel = "Designator_Cancel".Translate(),
                defaultDesc = "Designator_CancelDesc".Translate(),
                icon = ContentFinder<Texture2D>.Get("UI/Designators/Cancel"),
                action = TryCancel
            };
        }

        foreach (var slot in slots)
        {
            yield return new Command_Action
            {
                defaultLabel = slot.Label,
                defaultDesc = SlotDescription(slot),
                icon = slot.IsEmpty() ? Command.BGTex : slot.SlotIcon(),
                defaultIconColor = slot.IsEmpty() ? Color.white : slot.SlotColor(),
                action = () => ProcessInput(slot)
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

    private void ProcessInput(SlotLoadable slot)
    {
        var options = new List<FloatMenuOption>();
        if (!isGathering && slot.IsEmpty())
        {
            var pawn = GetPawn;
            foreach (var thingDef in slot.SlottableTypes)
            {
                var item = GetMap?.listerThings.ThingsOfDef(thingDef)
                    .Find(thing => pawn != null && GetMap.reservationManager.CanReserve(pawn, thing));
                if (item != null)
                {
                    options.Add(new FloatMenuOption($"{"Load".Translate()} {item.def.label}",
                        () => TryGiveLoadSlotJob(item), extraPartWidth: 29f));
                }
            }

            if (options.Count == 0)
            {
                options.Add(new FloatMenuOption("NoLoadOptions".Translate(), null));
            }
        }

        if (slot.SlotOccupant != null)
        {
            options.Add(new FloatMenuOption("Unload".Translate(slot.SlotOccupant.Label),
                () => TryEmptySlot(slot), extraPartWidth: 29f));
        }

        Find.WindowStack.Add(new FloatMenu(options));
    }

    private void TryGiveLoadSlotJob(Thing item)
    {
        var pawn = GetPawn;
        if (pawn == null)
        {
            return;
        }

        if (pawn.Drafted)
        {
            Messages.Message("IsDrafted".Translate(pawn.Label), MessageTypeDefOf.RejectInput);
            return;
        }

        isGathering = true;
        var job = JobMaker.MakeJob(SWSaberDefOf.GatherSlotItem, item);
        job.count = 1;
        pawn.jobs.TryTakeOrderedJob(job);
    }

    private void TryCancel()
    {
        var pawn = GetPawn;
        if (pawn?.CurJob?.def == SWSaberDefOf.GatherSlotItem)
        {
            pawn?.jobs.StopAll();
        }

        isGathering = false;
    }

    private static string SlotDescription(SlotLoadable slot)
    {
        var description = new StringBuilder(slot.DescriptionFlavor);
        if (slot.SlotOccupant == null)
        {
            return description.ToString();
        }

        description.AppendLine().AppendLine().AppendLine("CurrentlyLoaded".Translate(slot.SlotOccupant.LabelCap));
        if (slot.Def?.doesChangeColor == true)
        {
            description.AppendLine().AppendLine("Effects".Translate())
                .AppendLine($"  {"ChangesPrimaryColor".Translate()}");
        }

        if (slot.Def?.doesChangeStats != true || slot.SlotOccupant.TryGetComp<CompSlottedBonus>() is not { } bonus)
        {
            return description.ToString();
        }

        var stats = bonus.SpecialDisplayStats().ToList();
        if (stats.Count <= 0)
        {
            return description.ToString();
        }

        description.AppendLine().AppendLine("StatModifiers".Translate());
        foreach (var stat in stats)
        {
            description.AppendLine($"  {stat.LabelCap} {stat.ValueString}");
        }

        return description.ToString();
    }
}