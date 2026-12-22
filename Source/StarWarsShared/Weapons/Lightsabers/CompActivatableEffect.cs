using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.Sound;

namespace SWSaber;

public class CompActivatableEffect : CompUseEffect
{
    public enum State
    {
        Deactivated,
        Activated
    }

    private CompEquippable compEquippable;
    private State currentState;
    private Graphic graphicInt;
    private bool initialized;
    private bool showNow;
    private Sustainer sustainer;

    public CompProperties_ActivatableEffect Props => (CompProperties_ActivatableEffect)props;
    public Pawn GetPawn => compEquippable?.PrimaryVerb?.CasterPawn;
    public State CurrentState => currentState;
    public bool GizmosOnEquip => Props.gizmosOnEquip;

    public Graphic Graphic
    {
        get
        {
            if (graphicInt != null)
            {
                return graphicInt;
            }

            if (Props.graphicData == null)
            {
                Log.ErrorOnce($"{parent.def} has no activatable effect graphicData.", 764532);
                return BaseContent.BadGraphic;
            }

            graphicInt = Props.graphicData.Graphic.GetColoredVersion(
                parent.Graphic.Shader, parent.DrawColor, parent.DrawColorTwo);
            graphicInt = PostGraphicEffects(graphicInt);
            return graphicInt;
        }
    }

    public Texture2D IconActivate => !Props.uiIconPathActivate.NullOrEmpty()
        ? ContentFinder<Texture2D>.Get(Props.uiIconPathActivate)
        : TexCommand.GatherSpotActive;

    public Texture2D IconDeactivate => !Props.uiIconPathDeactivate.NullOrEmpty()
        ? ContentFinder<Texture2D>.Get(Props.uiIconPathDeactivate)
        : TexCommand.ClearPrioritizedWork;

    public virtual bool CanActivate()
    {
        return true;
    }

    public virtual bool CanDeactivate()
    {
        return true;
    }

    public bool IsActive()
    {
        return currentState == State.Activated;
    }

    public virtual bool TryActivate()
    {
        if (!CanActivate())
        {
            return false;
        }

        Activate();
        return true;
    }

    public virtual bool TryDeactivate()
    {
        if (!CanDeactivate())
        {
            return false;
        }

        Deactivate();
        return true;
    }

    public virtual void Activate()
    {
        graphicInt = null;
        currentState = State.Activated;
        PlaySound(Props.activateSound);
        StartSustainer();
        showNow = true;
    }

    public virtual void Deactivate()
    {
        currentState = State.Deactivated;
        PlaySound(Props.deactivateSound);
        EndSustainer();
        showNow = false;
        graphicInt = null;
    }

    public override void PostPostMake()
    {
        base.PostPostMake();
        CacheComps();
    }

    public override void PostExposeData()
    {
        base.PostExposeData();
        Scribe_Values.Look(ref initialized, "IsInitialized");
        Scribe_Values.Look(ref showNow, nameof(showNow));
        Scribe_Values.Look(ref currentState, nameof(currentState));
        if (Scribe.mode == LoadSaveMode.LoadingVars)
        {
            CacheComps();
        }
    }

    public override void CompTick()
    {
        if (!initialized)
        {
            initialized = true;
        }

        base.CompTick();
    }

    public IEnumerable<Gizmo> EquippedGizmos()
    {
        var pawn = GetPawn;
        if (Props.draftToUseGizmos && pawn?.Drafted != true)
        {
            yield break;
        }

        yield return new Command_Action
        {
            defaultLabel = IsActive() ? Props.DeactivateLabel : Props.ActivateLabel,
            icon = IsActive() ? IconDeactivate : IconActivate,
            action = () =>
            {
                if (IsActive())
                {
                    TryDeactivate();
                }
                else
                {
                    TryActivate();
                }
            }
        };
    }

    public override IEnumerable<Gizmo> CompGetGizmosExtra()
    {
        foreach (var gizmo in base.CompGetGizmosExtra())
        {
            yield return gizmo;
        }

        if (GizmosOnEquip)
        {
            yield break;
        }

        foreach (var gizmo in EquippedGizmos())
        {
            yield return gizmo;
        }
    }

    public override void Notify_Unequipped(Pawn pawn)
    {
        base.Notify_Unequipped(pawn);
        if (IsActive())
        {
            TryDeactivate();
        }
    }

    public virtual Graphic PostGraphicEffects(Graphic graphic)
    {
        return graphic;
    }

    public override void PostDraw()
    {
        base.PostDraw();
        if (!showNow)
        {
            return;
        }

        var graphic = new Graphic_RandomRotated(Graphic, 35f);
        graphic.Draw(GenThing.TrueCenter(parent.Position, parent.Rotation, parent.def.size, Props.Altitude),
            parent.Rotation, parent);
    }

    private void CacheComps()
    {
        compEquippable = parent.TryGetComp<CompEquippable>();
    }

    private void PlaySound(SoundDef sound)
    {
        var target = Props.gizmosOnEquip ? GetPawn : parent;
        if (sound != null && target?.MapHeld != null)
        {
            sound.PlayOneShot(SoundInfo.InMap(new TargetInfo(target.PositionHeld, target.MapHeld)));
        }
    }

    private void StartSustainer()
    {
        var pawn = GetPawn;
        if (Props.sustainerSound != null && pawn?.MapHeld != null)
        {
            sustainer ??= Props.sustainerSound.TrySpawnSustainer(SoundInfo.InMap(pawn));
        }
    }

    private void EndSustainer()
    {
        sustainer?.End();
        sustainer = null;
    }
}