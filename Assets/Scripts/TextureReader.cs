using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TextureReader : MonoBehaviour
{

    public Texture2D Texture;



    #region Make_Texture_Readable
    public Texture2D MakeTextureReadable(Texture2D texture, int newWidth, int newHeight)
    {
        byte[] pix = texture.GetRawTextureData();
        Texture2D readableTexture = new Texture2D(newWidth, newHeight, texture.format, false);
        readableTexture.LoadRawTextureData(pix);
        readableTexture.Apply();
        return readableTexture;


    }
    #endregion

}
