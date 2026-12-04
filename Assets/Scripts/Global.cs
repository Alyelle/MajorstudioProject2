using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;


public static class Global
{
    static MySceneManager sceneManager;
    // public static void Load()
    // {
    //     sceneManager = new();
    // }
}

public class MySceneManager
{
    public int[] levelSceneIDs = {1, 2, 3};
    public int loseSceneID = 3;
    public MySceneManager()
    {
        
    }
}