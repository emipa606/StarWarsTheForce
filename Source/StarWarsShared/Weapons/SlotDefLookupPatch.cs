using System;
using HarmonyLib;
using SWFactions;
using Verse;

namespace StarWarsShared.Weapons;

[HarmonyPatch(typeof(GenDefDatabase), nameof(GenDefDatabase.GetDefSilentFail))]
internal static class SlotDefLookupPatch
{
    [HarmonyPrefix]
    private static bool Prefix(Type type, string targetDefName, ref Def __result)
    {
        if (!typeof(SlotLoadableDef).IsAssignableFrom(type) &&
            !typeof(SWSaber.SlotLoadableDef).IsAssignableFrom(type))
        {
            return true;
        }

        var def = DefDatabase<ThingDef>.GetNamedSilentFail(targetDefName);
        __result = type.IsInstanceOfType(def) ? def : null;
        return false;
    }
}