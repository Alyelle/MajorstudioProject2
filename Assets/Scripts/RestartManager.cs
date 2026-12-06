using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class RestartManager : MonoBehaviour
{
    public bool restartToBeginning = true;
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (Keyboard.current != null && Keyboard.current.rKey.wasPressedThisFrame)
        {
            // Restart to the First Scene
            if (restartToBeginning)
            {
                // Alex: GLOBAL BAD (I didn't know how awful global variables were in Unity)
                Global.sceneManager.ToFirstLevel();
            }
            // Restart the Current Scene
            else
            {
                SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
            }
        }
    }
}
