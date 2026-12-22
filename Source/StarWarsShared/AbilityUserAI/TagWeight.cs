using System.Xml;
using Verse;

/*
 * Author: ChJees
 * Created: 2017-09-23
 */

namespace StarWarsShared.AbilityUserAI;

/// <summary>
///     Represents the weight of a tag.
/// </summary>
public class TagWeight(string tag, float weight)
{
    /// <summary>
    ///     Tag name.
    /// </summary>
    public string tag = tag;

    /// <summary>
    ///     Tag weight.
    /// </summary>
    public float weight = weight;

    public TagWeight() : this("", 0.0f)
    {
    }

    public void LoadDataFromXmlCustom(XmlNode xmlRoot)
    {
        if (xmlRoot.ChildNodes.Count != 1)
        {
            Log.Error("Misconfigured weight: " + xmlRoot.OuterXml);
            return;
        }

        tag = xmlRoot.Name;
        if (xmlRoot.FirstChild != null)
        {
            weight = (float)ParseHelper.FromString(xmlRoot.FirstChild.Value, typeof(float));
        }
    }

    public override string ToString()
    {
        return $"({weight}x {tag ?? "null"})";
    }

    public override int GetHashCode()
    {
        return (tag.GetHashCode() + (int)weight) << 16;
    }
}