using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MapLoader : MonoBehaviour
{
    public void LoadNewYork()
    {
        SceneManager.LoadScene(1);
    }

    public void LoadBarzeh()
    {
        SceneManager.LoadScene(2);
    }

    public void LoadOmaweyeen()
    {
        SceneManager.LoadScene(3);
    }

    public void LoadParis()
    {
        SceneManager.LoadScene(4);
    }
    public void LoadLondon()
    {
        SceneManager.LoadScene(5);
    }

    public void LoadMoscow()
    {
        SceneManager.LoadScene(6);
    }
}

