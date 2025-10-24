using System.Collections.Generic;
using System.Xml;
using UnityEngine;
using UnityEditor;


public class TerrainGenerator : MonoBehaviour
{

  
  

    [System.Obsolete]
    void Start()
    {


      HeightMapReader heightMapReader;

     TerrainTextrueReader terrainTexture;

     MapReader m;

    #region GEt_Boundary_from_OSM_Map
    //get boundary from OSM street map
        m = GetComponent<MapReader>();
        
        float originalMapWidth = m.bounds.AreaWidth;
        float originalMapHeight = m.bounds.AreaHeight;
        #endregion



        //create terrain ( size from boundary)
        GameObject t = Terrain.CreateTerrainGameObject(new TerrainData());
        Terrain terrain=t.GetComponent<Terrain>();
        terrain.terrainData.size = new Vector3((int)originalMapWidth, 100, (int)originalMapHeight);
        //terrain.transform.position = new Vector3(0, 0, 0);
        Debug.Log("Map width : " + terrain.terrainData.size.x);
        Debug.Log("Map height: " + terrain.terrainData.size.z);




        //read from Height Map Reader Class
        heightMapReader = GetComponent<HeightMapReader>();
        Texture2D heightMap = heightMapReader.Texture;
        Texture2D readableHeightMap = heightMapReader.MakeTextureReadable(heightMap, (int)originalMapWidth, (int)originalMapHeight);



        //read from Height Map Reader Class
        terrainTexture = GetComponent<TerrainTextrueReader>();
        Texture2D texture = terrainTexture.Texture;
        Texture2D readableTexture = terrainTexture.MakeTextureReadable(texture, (int)texture.width, (int)texture.height);
      


        //Apply Functions
        ApplyHeightmap(readableHeightMap, terrain.terrainData);
        ApplyTexture(readableTexture, terrain.terrainData);

    }




    #region ApplyHeightMap_Function
    public void ApplyHeightmap(Texture2D heightmap, TerrainData terrain)
    {
      
        int w = heightmap.width;
        int h = heightmap.height;
        int w2 = terrain.heightmapWidth;
        //int w2 = heightmap.width;
        float[,] heightmapData = terrain.GetHeights(0, 0, w2, w2);
        Color[] mapColors = heightmap.GetPixels();
        Color[] map = new Color[w2 * w2];
        if (w2 != w || h != w)
        {
          //Filter Mode : Point= No Filter
            if (heightmap.filterMode == FilterMode.Point)
            {
                float dx = (float)w / (float)w2;
                float dy = (float)h / (float)w2;
                for (int y = 0; y < w2; y++)
                {
                    int thisY = Mathf.FloorToInt(dy * y) * w;
                    int yw = y * w2;
                    for (int x = 0; x < w2; x++)
                    {
                        map[yw + x] = mapColors[Mathf.FloorToInt(thisY + dx * x)];
                    }
                }
            }
            // Otherwise resize using bilinear filtering
            else
            {
                float ratioX = (1.0f / ((float)w2 / (w - 1)));
                float ratioY = (1.0f / ((float)w2 / (h - 1)));
                for (int y = 0; y < w2; y++)
                {
                  
                    int yy = Mathf.FloorToInt(y * ratioY);
                    int y1 = yy * w;
                    int y2 = (yy + 1) * w;
                    int yw = y * w2;
                    for (int x = 0; x < w2; x++)
                    {
                        int xx = Mathf.FloorToInt(x * ratioX);
                        Color bl = mapColors[y1 + xx];
                        Color br = mapColors[y1 + xx + 1];
                        Color tl = mapColors[y2 + xx];
                        Color tr = mapColors[y2 + xx + 1];
                        float xLerp = x * ratioX - xx;
                        map[yw + x] = Color.Lerp(Color.Lerp(bl, br, xLerp), Color.Lerp(tl, tr, xLerp), y * ratioY - (float)yy);
                    }
                }
            }
           
        }
        else
        {
            // Use original if no resize is needed
            map = mapColors;
        }


        for (int y = 0; y < w2; y++)
        {
            for (int x = 0; x < w2; x++)
            {
                heightmapData[y, x] = map[y * w2 + x].grayscale*(100);
            }
        }
        terrain.SetHeights(0, 0, heightmapData);

    }
    #endregion





    #region ApplyTexture_Function
    [System.Obsolete]
    public void ApplyTexture(Texture2D terrainTexture, TerrainData terrainData)
    {
        SplatPrototype[] splat = new SplatPrototype[1];
        splat[0] = new SplatPrototype();
        splat[0].texture = new Texture2D((int)terrainTexture.width, (int)terrainTexture.height);
        splat[0].tileSize = new Vector2((int)(terrainData.size.x), (int)(terrainData.size.z));

        splat[0].texture = terrainTexture;

        TerrainLayer[] terrainLayer;
        terrainLayer = new TerrainLayer[splat.Length];
        terrainLayer[0] = new TerrainLayer();
        terrainLayer[0].diffuseTexture = splat[0].texture;
        terrainLayer[0].tileSize = splat[0].tileSize;
        terrainLayer[0].diffuseTexture.Apply(true);

        string path = "Assets/TerrainLayers/" + this.gameObject.name + "TerrainLayer.terrainLayer";
        AssetDatabase.CreateAsset(terrainLayer[0], path);
        //Selection.activeObject = this.gameObject;
        terrainData.terrainLayers = terrainLayer;


    }
    #endregion












}



