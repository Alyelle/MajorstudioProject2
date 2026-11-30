using UnityEngine;
using UnityEngine.UI;

public class QuitButton : MonoBehaviour
{
    [SerializeField] public Button b;

    void Awake()
    {
        b = GetComponent<Button>();
        b.onClick.AddListener(QuitGame);
    }

    public void QuitGame()
    {
        #if UNITY_EDITOR
             UnityEditor.EditorApplication.isPlaying = false;
        
        #else
             Application.Quit();
        #endif
    }

}
