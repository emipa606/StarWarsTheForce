using HarmonyLib;
using Verse;

namespace SWSaber;

[HarmonyPatch(typeof(Pawn), nameof(Pawn.PostApplyDamage))]
internal static class SlotLoadableDefensiveHealPatch
{
    [HarmonyPostfix]
    private static void Postfix(Pawn __instance)
    {
        if (__instance.Dead)
        {
            return;
        }

        foreach (var slot in __instance.equipment?.Primary?.TryGetComp<CompSlotLoadable>()?.Slots ?? [])
        {
            var healing = slot.SlotOccupant?.TryGetComp<CompSlottedBonus>()?.Props.defensiveHealChance;
            if (healing != null && Rand.Chance(healing.chance))
            {
                SlotLoadableUtility.Heal(__instance, healing.woundLimit, healing.amountRange);
            }
        }
    }
}