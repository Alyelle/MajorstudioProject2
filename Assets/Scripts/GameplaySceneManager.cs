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
    public Canvas canvas;
    public Camera realCamera;



    // Basic level behaviour
    public bool addGameplayDelay = false; // KEEP IT IN FALSE FOR NOW. THIS IS NOT IMPLEMENTED.
    public float gameplayDelay = 1;
    public int nextLevel = 1;
    // public bool scarejumpOnLosing = false;

    public enum LosingAction {DIAG_REPEAT, JUMPSCARE, DIAG_NEXT, NEXT}
    public LosingAction losingAction;


    // States:
    // 1. DialogueStarts
    // 2. SceneStarts
    // 3. CorrectEndDialogue
    // 4. IncorrectEndDialogue

    enum State {DIAG_START, GAME_START, DIAG_CORRECT, DIAG_INCORRECT}
    State state = State.DIAG_START;
    

    void Start()
    {
        Cursor.visible = false;
        Global.sceneManager = new()
        {
            nextLevel = nextLevel
        };

        if (shakeManager != null)
        {
            gameplayCursor.GetMousePos = shakeManager.GetGameplayCursor;
        }
        else gameplayCursor.GetMousePos = GetMousePos;
        
        gameTimer.OnGameTimeout.AddListener(GameLost);
        // blinkManager.OnEyesBurnt.AddListener(GameLost);
        homeManager.onAllHomesMatching.AddListener(GameWon);
        if (canvas.worldCamera == null) canvas.worldCamera = Camera.main;
        if (realCamera == null) realCamera = Camera.main;
        
        if (addGameplayDelay) StartCoroutine(DelayGameplay()); // I wonder if I have to free the coroutines on destroy.
        else state = State.GAME_START;
    }

    void OnDestroy()
    {
        Cursor.visible = true;
    }

    Vector2 GetMousePos()
    {
        Vector3 pos = Mouse.current.position.ReadValue();
        pos.z = 10;
        // print(pos);
        return realCamera.ScreenToWorldPoint(pos);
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

    void GameLost()
    {
        switch (losingAction)
        {
            case LosingAction.DIAG_REPEAT:
                GameLostDialogueEnd();

                // This would ideally display a dialogue. 
                // However, because I'm running out of time, I'll just make it so that it repeats instantly.
                // state = State.DIAG_INCORRECT; 
                // dialogueManager.IncorrectAnswer();
                break;
            case LosingAction.JUMPSCARE:
                Global.sceneManager.ToJumpscare();
                break;
            case LosingAction.NEXT:
                Global.sceneManager.ToNextLevel();
                break;
            case LosingAction.DIAG_NEXT:
                state = State.DIAG_CORRECT;
                dialogueManager.IncorrectAnswer();
                break;
        }

        // state = State.DIAG_INCORRECT;
        // dialogueManager.IncorrectAnswer();
        // if (scarejumpOnLosing)
        // {
        //     Global.sceneManager.ToJumpscare();
        // }
    }

    void GameWon()
    {
        GameWonDialogueEnd();
        // Ideally, this would display a dialogue. 
        // However, cause I'm running out of time, it will just go to the next level
        // state = State.DIAG_CORRECT;
        // dialogueManager.CorrectAnswer();
    }

    void GameWonDialogueEnd()
    {
        // print("you won lol, this is the end");
        Global.sceneManager.ToNextLevel();
    }

    void GameLostDialogueEnd()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

}
