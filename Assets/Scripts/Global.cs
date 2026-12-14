using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

// Alex Note: this global thing shouldn't exist. Instead, each scene should instantiate MySceneManager.
public static class Global
{
    public static MySceneManager sceneManager;
    // public static void Load()
    // {
    //     sceneManager = new();
    // }
}

public class MySceneManager
{
    // real scene indexes, ordered from level 0 to level 14
    // public int[] levelSceneIDs = {1, 2, 3};
    public int nextLevel = 1;
    public int levelOffset = 2;
    public int loseSceneID = 1;
    public MySceneManager()
    {
        // level = 0;
    }

    // Starts in level 0

    public void Restart()
    {
        
    }

    public void ToFirstLevel()
    {
        nextLevel = 0;
        ToNextLevel();
    }
    public void ToNextLevel()
    {
        SceneManager.LoadScene(levelOffset + nextLevel++);
    }

    public void ToMenu()
    {
        SceneManager.LoadScene(0);
    }

    public void ToJumpscare()
    {
        SceneManager.LoadScene(loseSceneID);
    }


}