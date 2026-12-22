using System.Linq;
using RimWorld;
using UnityEngine;
using Verse;

namespace SWSaber;

internal static class SlotLoadableUtility
{
    public static float StatOffset(Thing thing, StatDef stat)
    {
        var slots = thing?.TryGetComp<CompSlotLoadable>()?.Slots;
        if (slots == null)
        {
            return 0f;
        }

        var result = 0f;
        foreach (var slot in slots)
        {
            if (slot.Def?.doesChangeStats == true && slot.SlotOccupant?.TryGetComp<CompSlottedBonus>() is { } bonus)
            {
                result += bonus.GetStatOffset(stat);
            }
        }

        return result;
    }

    public static void Heal(Pawn pawn, int woundLimit, FloatRange amountRange)
    {
        var remaining = woundLimit;
        foreach (var injury in pawn.health.hediffSet.hediffs.OfType<Hediff_Injury>().InRandomOrder())
        {
            if (remaining == 0)
            {
                break;
            }

            if (injury.ShouldRemove || !injury.CanHealNaturally())
            {
                continue;
            }

            injury.Heal(Mathf.Min(amountRange.RandomInRange, injury.Severity));
            remaining--;
        }
    }
}