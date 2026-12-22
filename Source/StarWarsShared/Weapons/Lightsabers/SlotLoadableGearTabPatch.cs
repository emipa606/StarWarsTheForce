using System.Linq;
using HarmonyLib;
using RimWorld;
using UnityEngine;
using Verse;

namespace SWSaber;

[HarmonyPatch(typeof(ITab_Pawn_Gear), "DrawThingRow")]
internal static class SlotLoadableGearTabPatch
{
    private static readonly Color HighlightColor = new(0.5f, 0.5f, 0.5f, 1f);
    private static readonly Color LabelColor = new(0.9f, 0.9f, 0.9f, 1f);

    [HarmonyPostfix]
    private static void Postfix(ref float y, float width, Thing thing)
    {
        var slots = thing.TryGetComp<CompSlotLoadable>()?.Slots;
        if (slots == null)
        {
            return;
        }

        foreach (var occupant in slots.Select(slot => slot.SlotOccupant).Where(occupant => occupant != null))
        {
            var row = new Rect(0f, y, width, 28f);
            Widgets.InfoCardButton(row.width - 24f, y, occupant);
            row.width -= 24f;
            if (Mouse.IsOver(row))
            {
                GUI.color = HighlightColor;
                GUI.DrawTexture(row, TexUI.HighlightTex);
            }

            Widgets.ThingIcon(new Rect(4f, y, 28f, 28f), occupant);
            Text.Anchor = TextAnchor.MiddleLeft;
            GUI.color = LabelColor;
            Widgets.Label(new Rect(36f, y, width - 36f, 28f), occupant.LabelCap);
            GUI.color = Color.white;
            Text.Anchor = TextAnchor.UpperLeft;
            y += 28f;
        }
    }
}