using Verse;

namespace SWSaber;

public class CompProperties_ActivatableEffect : CompProperties
{
    public readonly bool autoActivateOnDraft = true;
    public readonly bool draftToUseGizmos = true;
    public string ActivateLabel;
    public string DeactivateLabel;
    public SoundDef activateSound;
    public AltitudeLayer altitudeLayer;
    public SoundDef deactivateSound;
    public bool gizmosOnEquip;
    public GraphicData graphicData;
    public SoundDef sustainerSound;
    public string uiIconPathActivate;
    public string uiIconPathDeactivate;

    protected CompProperties_ActivatableEffect()
    {
        compClass = typeof(CompActivatableEffect);
    }

    public float Altitude => altitudeLayer.AltitudeFor();
}