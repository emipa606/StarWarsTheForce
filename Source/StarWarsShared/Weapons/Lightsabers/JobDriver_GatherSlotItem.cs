using System.Collections.Generic;
using System.Diagnostics;
using Verse;
using Verse.AI;
using Verse.Sound;

namespace SWSaber;

public class JobDriver_GatherSlotItem : JobDriver
{
    public override bool TryMakePreToilReservations(bool errorOnFailed)
    {
        return true;
    }

    [DebuggerHidden]
    protected override IEnumerable<Toil> MakeNewToils()
    {
        yield return Toils_Reserve.Reserve(TargetIndex.A);
        var goToItem = new Toil
        {
            initAction = () => pawn.pather.StartPath(TargetThingA, PathEndMode.ClosestTouch),
            defaultCompleteMode = ToilCompleteMode.PatherArrival
        };
        goToItem.FailOnDespawnedNullOrForbidden(TargetIndex.A);
        yield return goToItem;
        yield return new Toil
        {
            initAction = () =>
            {
                var item = job.targetA.Thing;
                var weapon = pawn.equipment?.Primary;
                if (item == null || weapon == null)
                {
                    EndJobWith(JobCondition.Incompletable);
                    return;
                }

                var comp = weapon.TryGetComp<CompSlotLoadable>();
                var loaded = comp?.TryLoadSlot(item) ??
                             weapon.TryGetComp<SWFactions.CompSlotLoadable>()?.TryLoadSlot(item) == true;
                if (loaded)
                {
                    weapon.def.soundInteract?.PlayOneShot(new TargetInfo(pawn.Position, pawn.Map));
                }
                else
                {
                    EndJobWith(JobCondition.Incompletable);
                }
            },
            defaultCompleteMode = ToilCompleteMode.Instant
        };
    }
}