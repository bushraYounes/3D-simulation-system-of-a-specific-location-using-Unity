using System.Collections;
using System.Collections.Generic;
using UnityEngine;

class TerrainTextrueReader : TextureReader
{

    public Color[] GetPixelsColorsFromTexture(Texture2D texture)
    {
        Color[] mapColors;
        if (texture.isReadable)
        {
            mapColors = texture.GetPixels();
        }
        else
        {
            Texture2D readableTexture = MakeTextureReadable(texture, (int)texture.width, (int)texture.height);
            mapColors = readableTexture.GetPixels();
        }
        return mapColors;
    }
}