using UnityEngine;

public class MenuManager : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public int nextLevel;
    void Start()
    {
        Global.sceneManager = new()
            {
                nextLevel = nextLevel
            };
        
    }


    // Update is called once per frame
    void Update()
    {
        
    }
}
