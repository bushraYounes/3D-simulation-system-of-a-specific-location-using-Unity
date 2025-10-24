using System;
using System.Collections.Generic;
using System.Xml;
using UnityEngine;

class MapReader : MonoBehaviour
{
    [HideInInspector]
    public Dictionary<ulong, OsmNode> nodes;

    [HideInInspector]
    public List<OsmWay> ways;

    [HideInInspector]
    public OsmBounds bounds;

    public string resourceFile;

    public bool IsReady { get; private set; }


    private float[,] altitudes;

    //public static event EventHandler OnMapReady;

    void Start()
    {


        HeightMapReader heightMapReader;



        nodes = new Dictionary<ulong, OsmNode>();
        ways = new List<OsmWay>();

        var txtAsset = Resources.Load<TextAsset>("OSMFiles/" + resourceFile);

        XmlDocument doc = new XmlDocument();
        doc.LoadXml(txtAsset.text);


        SetBounds(doc.SelectSingleNode("/osm/bounds"));

        int mapWidth = bounds.AreaWidth;
        int mapHeight = bounds.AreaHeight;




        //read heights from Height Map Reader Class
        heightMapReader = GetComponent<HeightMapReader>();
        Texture2D heightMap = heightMapReader.Texture;
        Texture2D readableHeightMap = heightMapReader.MakeTextureReadable(heightMap, mapWidth, mapHeight);
        altitudes = heightMapReader.GetHeightsFromReadableHeightMap(readableHeightMap);


        //internalNodesIDs=
        GetInternalNodes(doc.SelectNodes("/osm/node"));
        GetWays(doc.SelectNodes("/osm/way"));

        IsReady = true;
        //if (OnMapReady != null)
        //{
        //    OnMapReady.Invoke(this, EventArgs.Empty);
        //}
    }


    void GetWays(XmlNodeList xmlNodeList)
    {

        foreach (XmlNode w in xmlNodeList)
        {
            OsmWay way = new OsmWay(w);


            ways.Add(way);
        }
    }

    void GetInternalNodes(XmlNodeList xmlNodeList)
    {
        foreach (XmlNode n in xmlNodeList)
        {
            OsmNode node = new OsmNode(n);

            //adding only the internal nodes (nodes in map boundary)
            if (!isOutOfBoundary(bounds.AreaWidth, bounds.AreaHeight, node))
            {
                //make it internal
                OsmNode internalNode = node.makeNodeInternal(node);

                int x = (int)(internalNode.X - bounds.MinLon);
                int y = (int)(internalNode.Y - bounds.MinLat);

                //adding altitude to nodes
                float nodeHeight = altitudes[x, y];
                Vector3 newLocation = new Vector3(x, nodeHeight, y);
                OsmNode nodeWithAlt = internalNode.setNewLocation(internalNode, newLocation);

                nodes[nodeWithAlt.ID] = nodeWithAlt;

            }
            else//for external nodes
            {
                int x = (int)(node.X - bounds.Centre.x);
                int y = (int)(node.Y - bounds.Centre.z);
                float nodeHeight;

                #region 8 externalCases
                if (x <= 0)//left
                {
                    if (y >= 0 && y < bounds.AreaHeight)//case 1
                    {
                        nodeHeight = altitudes[0, y];
                        //Debug.Log("case 1 " + nodeHeight);
                        //Debug.Log("_____________________________");
                    }
                    else if (y >= bounds.AreaHeight)//case 5
                    {
                        nodeHeight = altitudes[0, bounds.AreaHeight - 1];
                        //Debug.Log("case 5 " + nodeHeight); 
                        //Debug.Log("_____________________________");
                    }
                    else//case 8
                    {
                        nodeHeight = altitudes[0, 0];
                        //Debug.Log("case 8 " + nodeHeight);
                        //Debug.Log("_____________________________");
                    }
                }
                else if (x >= bounds.AreaWidth)//right
                {
                    if (y >= 0 && y < bounds.AreaHeight)//case 3
                    {
                        nodeHeight = altitudes[bounds.AreaWidth - 1, y];
                        //Debug.Log("case 3 " + nodeHeight);
                        //Debug.Log("_____________________________");
                    }
                    else if (y >= bounds.AreaHeight)//case 6
                    {
                        nodeHeight = altitudes[bounds.AreaWidth - 1, bounds.AreaHeight - 1];
                        //Debug.Log("case 6 " + nodeHeight);
                        //Debug.Log("_____________________________");
                    }
                    else//case 7
                    {
                        nodeHeight = altitudes[bounds.AreaWidth - 1, 0];
                        //Debug.Log("case 7 " + nodeHeight);
                        //Debug.Log("_____________________________");
                    }

                }
                else
                {
                    if (y >= bounds.AreaHeight)//case 2
                    {
                        nodeHeight = altitudes[x, bounds.AreaHeight - 1];
                        //Debug.Log("case 2 " + nodeHeight);
                        //Debug.Log("_____________________________");
                    }
                    else if (y <= 0)
                    {
                        nodeHeight = altitudes[x, 0];
                        //Debug.Log("case 4 " + nodeHeight);
                        //Debug.Log("_____________________________");
                    }
                    else
                    {

                        nodeHeight = altitudes[x, y];
                        //Debug.Log("case mainnnnnnnnnnnnnnnnnnnnnn " + nodeHeight);
                        //Debug.Log("_____________________________");
                    }
                }

                #endregion


                Vector3 newLocation = new Vector3(x, nodeHeight, y);
                OsmNode nodeWithAlt = node.setNewLocation(node, newLocation);

                nodes[nodeWithAlt.ID] = nodeWithAlt;

            }

        }

    }




    void SetBounds(XmlNode xmlNode)
    {
        bounds = new OsmBounds(xmlNode);
    }



    public bool isOutOfBoundary(int areaWidth, int areaHeight, OsmNode node)
    {

        int x = (int)(node.X - bounds.MinLon);
        int y = (int)(node.Y - bounds.MinLat);
        if (x > 0 && x < areaWidth && y > 0 && y < areaHeight)
        {
            return false;
        }
        else return true;

    }



    public OsmWay GetRoad()
    {
        OsmWay choosenRoad;
        List<OsmWay> allRoadsInMap = this.ways.FindAll((w) => { return w.IsRoad; });
        choosenRoad = allRoadsInMap[0];
        foreach (var way in allRoadsInMap)
        {
            //make sure that the choosen road is long enough and an internal one //check if first and last noads are internals
            if (way.NodeIDs.Count > 10
                 && this.nodes[way.NodeIDs[0]].isInternal == true
                 && this.nodes[way.NodeIDs[way.NodeIDs.Count - 1]].isInternal == true)
            {
                choosenRoad = way;
                break;
            }

        }
        return choosenRoad;

    }

}