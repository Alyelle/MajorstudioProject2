using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class GameplaySceneManager : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public MouseMove gameplayCursor;
    public ShakeManager shakeManager;
    public GameTimer gameTimer;
    public BlinkManager blinkManager;
    public HomeManager homeManager;

    void Start()
    {
        if (shakeManager != null)
        {
            gameplayCursor.GetMousePos = shakeManager.GetGameplayCursor;
        }
        else gameplayCursor.GetMousePos = Mouse.current.position.ReadValue;
        
        gameTimer.OnGameTimeout.AddListener(GameLost);
        blinkManager.OnEyesBurnt.AddListener(GameLost);
        homeManager.onAllHomesMatching.AddListener(GameWon);
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    void GameLost()
    {
        print("you lose lol, reset to the first level");
        SceneManager.LoadScene(3); // Loads the first level
    }

    void GameWon()
    {
        print("you won lol, this is the end");
        LoadNextScene();
    }

    void LoadNextScene()
    {
        // This function runs for everything except for the last scene (ie END_VICTORY) - 11/30
        int nextSceneIndex = SceneManager.GetActiveScene().buildIndex + 1;
        if (nextSceneIndex < SceneManager.sceneCountInBuildSettings)
        {
            SceneManager.LoadScene(nextSceneIndex);
        }
    }
}
