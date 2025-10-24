using System.Xml;
using UnityEngine;


class OsmBounds : BaseOsm
{
    /// <summary>
    /// Minimum latitude 
    /// </summary>
    public float MinLat { get; private set; }

    /// <summary>
    /// Maximum latitude 
    /// </summary>
    public float MaxLat { get; private set; }

    /// <summary>
    /// Minimum longitude 
    /// </summary>
    public float MinLon { get; private set; }

    /// <summary>
    /// Maximum longitude 
    /// </summary>
    public float MaxLon { get; private set; }

    /// <summary>
    /// Centre of the map in Unity units.
    /// </summary>
    public Vector3 Centre { get; private set; }


    public int AreaWidth { get; private set; }


    public int AreaHeight { get; private set; }

    public OsmBounds(XmlNode node)
    {
        // Get the values from the node
        MinLat = (float)MercatorProjection.latToY(GetAttribute<float>("minlat", node.Attributes));
        MaxLat = (float)MercatorProjection.latToY(GetAttribute<float>("maxlat", node.Attributes));
        MinLon = (float)MercatorProjection.lonToX(GetAttribute<float>("minlon", node.Attributes));
        MaxLon = (float)MercatorProjection.lonToX(GetAttribute<float>("maxlon", node.Attributes));

        // Create the centre location
        AreaWidth = (int)(MaxLon - MinLon);
        AreaHeight = (int)(MaxLat - MinLat);

        Centre = new Vector3(MinLon, 0, MinLat);


    }
}