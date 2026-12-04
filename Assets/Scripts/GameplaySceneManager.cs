using System.Collections;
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
    public GameDialogueManager dialogueManager;



    // Basic level behaviour
    public bool addGameplayDelay = false; // KEEP IT IN FALSE FOR NOW. THIS IS NOT IMPLEMENTED.
    public float gameplayDelay = 1;


    // States:
    // 1. DialogueStarts
    // 2. SceneStarts
    // 3. CorrectEndDialogue
    // 4. IncorrectEndDialogue

    enum State {DIAG_START, GAME_START, DIAG_CORRECT, DIAG_INCORRECT}
    State state = State.DIAG_START;
    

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
        
        if (addGameplayDelay) StartCoroutine(DelayGameplay()); // I wonder if I have to free the coroutines on destroy.
        else state = State.GAME_START;
    }

    IEnumerator DelayGameplay()
    {
        yield return new WaitForSecondsRealtime(gameplayDelay);
        state = State.GAME_START;

    }

    // Update is called once per frame
    void Update()
    {
        switch (state)
        {
            case State.DIAG_CORRECT:
                if (Mouse.current.leftButton.wasPressedThisFrame)
                {
                    GameWonDialogueEnd();
                }
                break;
            case State.DIAG_INCORRECT:
                if (Mouse.current.leftButton.wasPressedThisFrame)
                {
                    GameLostDialogueEnd();
                }
                break;
        }
    }

    // AJ: The submit button should call THESE!!!! (GameLost and GameWon)
    void GameLost()
    {
        state = State.DIAG_INCORRECT;
        dialogueManager.IncorrectAnswer();
    }

    void GameWon()
    {
        state = State.DIAG_CORRECT;
        dialogueManager.CorrectAnswer();
    }

    void GameWonDialogueEnd()
    {
        print("you won lol, this is the end");
        LoadNextScene();
    }

    void GameLostDialogueEnd()
    {
        print("you lose lol, reset to the first level");
        SceneManager.LoadScene(3); // Loads the first level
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
