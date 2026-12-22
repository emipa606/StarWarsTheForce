using System.Collections.Generic;
using System.Text;
using RimWorld;
using UnityEngine;
using Verse;

namespace StarWarsShared.AbilityUser;

public class CompAbilityItem : ThingComp
{
    // TODO: Should these exist or only in CompAbilityUser.temporaryWeaponPowers?
    // Abilities is currently never used within the framework (only Props.Abilities is used),
    // while AbilityUserTarget is set via Harmony patches.
    // For backwards compatibility, in case any other mod is using these, must leave these as-is,
    // including the potentially wasteful empty List initialization.
    public List<PawnAbility> Abilities = new(0);
    public CompAbilityUser AbilityUserTarget;

    // Compatibility note: as of 2020-10-20, a mod (A RimWorld of Magic) uses reflection to access this to
    // work around a now-fixed oversight where PostDrawExtraSelectionOverlays constantly logged "NoOverlay".
    private Graphic Overlay;

    public CompProperties_AbilityItem Props => (CompProperties_AbilityItem)props;

    public virtual Graphic GetOverlayGraphic()
    {
        // TODO: Remove - UI/Glow_Corrupt texture was never added to JecsTools.
        //return GraphicDatabase.Get<Graphic_Single>("UI/Glow_Corrupt", ShaderDatabase.MetaOverlay, Vector2.one, Color.white);
        return null;
    }

    public override void PostSpawnSetup(bool respawningAfterLoad)
    {
        if (parent.def.tickerType == TickerType.Never)
        {
            parent.def.tickerType = TickerType.Rare;
        }

        base.PostSpawnSetup(respawningAfterLoad);

        Overlay = GetOverlayGraphic();
        Find.TickManager.RegisterAllTickabilityFor(parent);
    }

    //public override void CompTick() { }
    //public override void CompTickRare() { }

    public override void PostDrawExtraSelectionOverlays()
    {
        if (Overlay == null)
        {
            return;
        }

        var drawPos = parent.DrawPos;
        drawPos.y = AltitudeLayer.MoteOverhead.AltitudeFor();
        var s = new Vector3(2.0f, 2.0f, 2.0f);
        var matrix = Matrix4x4.TRS(drawPos, Quaternion.AngleAxis(0, Vector3.up), s);
        Graphics.DrawMesh(MeshPool.plane10, matrix, Overlay.MatSingle, 0);
    }

    public override void Notify_Equipped(Pawn pawn)
    {
        base.Notify_Equipped(pawn);
        var abilityUserClass = Props.AbilityUserClass;
        var abilities = Props.Abilities;
        //Log.Message("  Found CompAbilityItem, for CompAbilityUser of " + abilityUserClass);
        foreach (var cau in pawn.GetCompAbilityUsers())
        {
            AddAbilityFunc addAbilityFunc = parent is Apparel ? cau.AddApparelAbility : cau.AddWeaponAbility;
            //Log.Message("  Found CompAbilityUser, " + cau + " : " + cau.GetType() + ":" + abilityUserClass);
            if (cau.GetType() != abilityUserClass)
            {
                continue;
            }

            //Log.Message("  and they match types");
            AbilityUserTarget = cau;
            foreach (var abdef in abilities)
            {
                addAbilityFunc(abdef);
            }
        }
    }

    public override void Notify_Unequipped(Pawn pawn)
    {
        base.Notify_Unequipped(pawn);
        //Log.Message("  Found CompAbilityItem, for CompAbilityUser of " + Props.AbilityUserClass);
        foreach (var cau in pawn.GetCompAbilityUsers())
        {
            RemoveAbilityFunc removeAbilityFunc =
                parent is Apparel ? cau.RemoveApparelAbility : cau.RemoveWeaponAbility;
            //Log.Message("  Found CompAbilityUser, " + cau + " : " + cau.GetType() + ":" + Props.AbilityUserClass);
            if (cau.GetType() != Props.AbilityUserClass)
            {
                continue;
            }

            //Log.Message("  and they match types");
            foreach (var abdef in Props.Abilities)
            {
                removeAbilityFunc(abdef);
            }
        }
    }

    public override string GetDescriptionPart()
    {
        var s = new StringBuilder();

        switch (Props.Abilities.Count)
        {
            case 1:
                s.Append("Item Ability:");
                break;
            case > 1:
                s.Append("Item Abilities:");
                break;
        }

        foreach (var pa in Props.Abilities)
        {
            s.Append("\n\n");
            s.Append(pa.label.CapitalizeFirst());
            s.Append(" - ");
            s.Append(pa.GetDescription());
        }

        return s.ToString();
    }

    private delegate void AddAbilityFunc(AbilityDef abilityDef, bool activenow = true, float savedTicks = -1);

    private delegate void RemoveAbilityFunc(AbilityDef abilityDef);
}