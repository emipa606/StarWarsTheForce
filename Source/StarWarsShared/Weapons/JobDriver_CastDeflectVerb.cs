using System.Collections.Generic;
using RimWorld;
using Verse.AI;

namespace StarWarsShared.Weapons;

public class JobDriver_CastDeflectVerb : JobDriver
{
    public override bool TryMakePreToilReservations(bool errorOnFailed)
    {
        return true;
    }

    protected override IEnumerable<Toil> MakeNewToils()
    {
        yield return Toils_Misc.ThrowColonistAttackingMote(TargetIndex.A);
        yield return Toils_Combat.CastVerb(TargetIndex.A, TargetIndex.B, false);
    }
}