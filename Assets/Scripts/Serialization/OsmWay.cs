using UnityEngine;
using System.Collections.Generic;
using System.Xml;

class OsmWay : BaseOsm
{

    public ulong ID { get; private set; }

    public bool Visible { get; private set; }

    public List<ulong> NodeIDs { get; private set; }

    public bool IsBoundary { get; private set; }

    public bool IsBuilding { get; private set; }

    public bool IsRoad { get; private set; }

    public float Level { get; private set; }

    public string Name { get; private set; }


    public OsmWay(XmlNode way)
    {

        NodeIDs = new List<ulong>();
        int max = 40;
        int min = 5;

        Level = (float)(Random.Range(min, max));

        Name = "";

        // Get the data from the attributes
        ID = GetAttribute<ulong>("id", way.Attributes);
        Visible = GetAttribute<bool>("visible", way.Attributes);




        XmlNodeList nds = way.SelectNodes("nd");
        foreach (XmlNode n in nds)
        {
            ulong refNo = GetAttribute<ulong>("ref", n.Attributes);
            NodeIDs.Add(refNo);

        }

        if (NodeIDs.Count > 1)
        {
            IsBoundary = NodeIDs[0] == NodeIDs[NodeIDs.Count - 1];
        }

        // Read the tags
        XmlNodeList tags = way.SelectNodes("tag");
        foreach (XmlNode t in tags)
        {
            string key = GetAttribute<string>("k", t.Attributes);
            if (key == "building:levels")
            {
                Level = 3.0f * GetAttribute<float>("v", t.Attributes);//each level 1 meter
            }
            else if (key == "height")
            {
                Level = 0.3048f * GetAttribute<float>("v", t.Attributes);//height in feet(each feet = 0.3048 meter
            }
            else if (key == "building")
            {
                IsBuilding = true;
            }
            else if (key == "highway")
            {
                IsRoad = true;
            }
            else if (key == "name")
            {
                Name = GetAttribute<string>("v", t.Attributes);
            }
        }
    }



}