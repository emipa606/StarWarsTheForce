using System.Collections.Generic;
using Verse;
using Verse.AI;
using Verse.Sound;

namespace SWFactions;

public class JobDriver_GatherSlotItem : JobDriver
{
    public override bool TryMakePreToilReservations(bool errorOnFailed)
    {
        return true;
    }

    protected override IEnumerable<Toil> MakeNewToils()
    {
        yield return Toils_Reserve.Reserve(TargetIndex.A);
        yield return Toils_Goto.GotoThing(TargetIndex.A, PathEndMode.ClosestTouch);
        yield return new Toil
        {
            initAction = () =>
            {
                var item = job.targetA.Thing;
                if (item == null || pawn.equipment.Primary is not { } weapon ||
                    weapon.TryGetComp<CompSlotLoadable>() is not { } comp)
                {
                    return;
                }

                if (comp.TryLoadSlot(item))
                {
                    weapon.def.soundInteract?.PlayOneShot(new TargetInfo(pawn.Position, pawn.Map));
                }
            },
            defaultCompleteMode = ToilCompleteMode.Instant
        };
    }
}