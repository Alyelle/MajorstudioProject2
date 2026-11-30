using UnityEngine;

[RequireComponent(typeof(RectTransform))]
[RequireComponent(typeof(BoxCollider2D))]
[RequireComponent(typeof(Rigidbody2D))]
public class Textbox : MonoBehaviour
{
    #region Serialized
    public int matchID;
    public MonoBehaviour moveBehaviour; // handles DVD movement, or whatever movement we want
    #endregion

    #region Variables

    // Components
    private RectTransform rectTransform;
    private BoxCollider2D collider;
    private Rigidbody2D rb;

    // Parent UI Canvas
    private Canvas canvas;

    // TextboxHome
    private TextboxHome textboxHome;

    // States
    private bool isDragging;
    private bool isOverlapping;

#endregion

    void Start()
    {
        // RectTransform
        rectTransform = GetComponent<RectTransform>();

        // Collider
        collider = GetComponent<BoxCollider2D>();
        collider.isTrigger = true;
        collider.size = rectTransform.rect.size;

        // Rigidbody
        rb = GetComponent<Rigidbody2D>();
        rb.bodyType = RigidbodyType2D.Kinematic;

        // Canvas
        canvas = GetComponentInParent<Canvas>();

        if (moveBehaviour != null) moveBehaviour.enabled = true;
    }

    void OnTriggerEnter2D(Collider2D collision) 
    {
        if (collision.TryGetComponent<TextboxHome>(out TextboxHome aux))
        {
            isOverlapping = true;
            textboxHome = aux;
        }
    }

    void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.GetComponent<TextboxHome>() == textboxHome)
        {
            isOverlapping = false;
            textboxHome = null;
        }
    }

    public void OnMouseClick()
    {
        if (moveBehaviour != null) moveBehaviour.enabled = false;
        isDragging = true;
        if (canvas != null)
        {
            // transform.SetParent(canvas.transform, true); //
            transform.SetAsLastSibling(); // brings it to the front of the screen
        }
    }

    public void FollowMouse(Vector2 mousePos)
    {
        if (isDragging)
        {
            transform.position = mousePos;
        }
    }

    public void OnMouseRelease()
    {
        // If it's overlapping over its home, then snap
        bool willMoveFlag = true;
        if (isDragging && isOverlapping && textboxHome != null)
        {
            // transform.SetParent(textboxHome.transform, false); // false to snap
            // transform.localPosition = Vector3.zero;
            if (textboxHome.CheckMatch(matchID))
            {
                willMoveFlag = false;
                transform.position = textboxHome.transform.position;
            }
            
        }
        isDragging = false;
        if (moveBehaviour != null && willMoveFlag) moveBehaviour.enabled = true;
        
    }
}
