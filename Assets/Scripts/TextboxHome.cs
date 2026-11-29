using UnityEngine;
using UnityEngine.Events;

[RequireComponent(typeof(RectTransform))]
[RequireComponent(typeof(BoxCollider2D))]
public class TextboxHome : MonoBehaviour
{
    private RectTransform rectTransform;
    private BoxCollider2D collider;
    public bool matched = false;
    public UnityEvent OnMatchSuccess = new(); // set by code in the HomeManager
    public int matchID;
    
    void Start()
    {
        rectTransform = GetComponent<RectTransform>();
        collider = GetComponent<BoxCollider2D>();
        collider.isTrigger = true;
        collider.size = rectTransform.rect.size;
    }

    public bool CheckMatch(int id)
    {
        if (matchID == id)
        {
            matched = true;
            OnMatchSuccess.Invoke();
            return true;
        }
        else
        {
            return false;
        }
    }
}
