using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HeightMapReader : TextureReader
{

    #region GetHeights_Function_From_HeightMap_Texture
    public float[,] GetHeightsFromReadableHeightMap(Texture2D heightMap)
    {
        
        Color[] mapColors = heightMap.GetPixels();
        float[,] h = new float[heightMap.width, heightMap.height];

        for (int i = 0; i < heightMap.width; i++)
        {
            for (int j = 0; j < heightMap.height; j++)
            {
                if((j * heightMap.width + i)>=mapColors.Length)
                {
                    Debug.Log("ouuuuut of range of color array "+j * heightMap.width + i);
                }
                else
                {
                    float temp = (mapColors[j * heightMap.width + i].grayscale) * (100)+1;
                    h[i, j] = temp;//(float)terrainData.size.y
                }
            }
        }

        return h;
    }
    #endregion



}
