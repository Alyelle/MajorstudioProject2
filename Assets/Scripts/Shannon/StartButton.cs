using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class StartButton : MonoBehaviour
{
    [SerializeField] public Button b;
    [SerializeField] public string sceneName;

    void Awake()
    {
        b = GetComponent<Button>();
        b.onClick.AddListener(StartGame);
    }

    void StartGame()
    {
        Debug.Log("d");
        // SceneManager.LoadScene(sceneName);

        // hardcoded af
        Global.sceneManager.ToFirstLevel();
    }

}
