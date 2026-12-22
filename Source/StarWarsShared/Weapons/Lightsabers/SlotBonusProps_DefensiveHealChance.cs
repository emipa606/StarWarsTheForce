using Verse;

namespace SWSaber;

public class SlotBonusProps_DefensiveHealChance
{
    public readonly float chance = 0.05f;
    public FloatRange amountRange = new(float.PositiveInfinity, float.PositiveInfinity);
    public int woundLimit;
}