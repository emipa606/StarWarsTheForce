using UnityEngine;
using Verse;

namespace StarWarsShared.AbilityUser;

[StaticConstructorOnStartup]
public static class AbilityButtons
{
    public static readonly Texture2D EmptyTex = SolidColorMaterials.NewSolidColorTexture(Color.clear);
    public static readonly Texture2D FullTex = SolidColorMaterials.NewSolidColorTexture(0.5f, 0.5f, 0.5f, 0.6f);
}