using UnityEngine;
using UnityEngine.Events;

[RequireComponent(typeof(RectTransform))]
[RequireComponent(typeof(BoxCollider2D))]
public class TextboxHome : MonoBehaviour
{
    [SerializeField] private RectTransform rectTransform;
    private BoxCollider2D collider;
    private Textbox snappedTextbox;
    public bool matched = false;
    public UnityEvent OnMatchSuccess = new(); // set by code in the HomeManager
    public int matchID;
    
    void Start()
    {
        // rectTransform = GetComponent<RectTransform>();
        collider = GetComponent<BoxCollider2D>();
        collider.isTrigger = true;
        collider.size = rectTransform.rect.size;
    }

    public void SetTextbox(Textbox textbox)
    {
        // removing the snappedTextbox in the most hardcoded way possible cause it's almost 11PM
        if (snappedTextbox!=null)
        {
            Textbox aux = snappedTextbox;
            aux.GetOut();
        }

        snappedTextbox = textbox;
    }

    public void RemoveTextbox(Textbox textbox)
    {
        if (snappedTextbox == textbox)
        {
            snappedTextbox = null;
            matched = false;
        }
    }

    public bool CheckMatch()
    {
        bool wasMatched = matched;
        matched = snappedTextbox != null && matchID == snappedTextbox.matchID;
        if (matched && !wasMatched)
        {
            OnMatchSuccess.Invoke();
        }
        return matched;
    }
}
