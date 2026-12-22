using RimWorld;
using Verse;

namespace SWFactions;

public class StatWorker_DeflectionChance : StatWorker
{
    public override float GetValueUnfinalized(StatRequest req, bool applyPostProcess = true)
    {
        if (req.Thing is Pawn pawn && pawn.equipment?.Primary?.TryGetComp<CompDeflector>() is { } deflector)
        {
            return deflector.GetDeflectionChance();
        }

        return 0f;
    }
}