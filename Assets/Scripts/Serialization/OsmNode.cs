using System.Xml;
using UnityEngine;
using System.Collections.Generic;
using UnityEditor;

class OsmNode : BaseOsm
{

    public ulong ID { get; private set; }

    public float Latitude { get; private set; }

    public float Longitude { get; private set; }

    public float X { get; private set; }

    public float Y { get; private set; }

    public float Z { get; private set; }


    public bool isInternal { get; private set; }


    public static implicit operator Vector3(OsmNode node)
    {
        return new Vector3(node.X, node.Z, node.Y);
    }

    public OsmNode(XmlNode node)
    {
        // Get the attribute values
        ID = GetAttribute<ulong>("id", node.Attributes);
        Latitude = GetAttribute<float>("lat", node.Attributes);
        Longitude = GetAttribute<float>("lon", node.Attributes);

        // Calculate the position in Unity units

        X = (float)MercatorProjection.lonToX(Longitude);
        Y = (float)MercatorProjection.latToY(Latitude);
        Z = 0;//default value for altitude


        isInternal = false;//default value


    }


    public OsmNode setNewLocation(OsmNode node, Vector3 newLocation)
    {
        OsmNode temp = node;
        temp.X = newLocation.x;
        temp.Y = newLocation.z;
        temp.Z = newLocation.y;

        return temp;
    }

    public OsmNode makeNodeInternal(OsmNode node)
    {
        node.isInternal = true;
        return node;
    }
}
