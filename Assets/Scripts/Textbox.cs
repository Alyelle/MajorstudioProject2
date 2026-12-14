using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(RectTransform))]
[RequireComponent(typeof(BoxCollider2D))]
[RequireComponent(typeof(Rigidbody2D))]
public class Textbox : MonoBehaviour
{
    #region Serialized
    public int matchID;
    public MonoBehaviour moveBehaviour; // handles DVD movement, or whatever movement we want
    [SerializeField] private RectTransform visuals;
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

    private List<TextboxHome> textboxHomes = new ();

    // States
    private bool isDragging;
    private bool isOverlapping;

    private bool connected = false;

#endregion

    void Start()
    {
        // RectTransform
        rectTransform = visuals;

        // Collider
        collider = GetComponent<BoxCollider2D>();
        collider.isTrigger = true;
        collider.size = rectTransform.rect.size;

        // Rigidbody
        rb = GetComponent<Rigidbody2D>();
        rb.bodyType = RigidbodyType2D.Kinematic;

        // Canvas
        canvas = GetComponentInParent<Canvas>();

        if (moveBehaviour != null) 
        {
            connected = false;  
            moveBehaviour.enabled = true;
        }
    }

    void Update()
    {
        if (connected)
        {
            transform.position = textboxHome.transform.position;
        }
    }

    void OnTriggerEnter2D(Collider2D collision) 
    {
        if (collision.TryGetComponent<TextboxHome>(out TextboxHome aux))
        {
            // isOverlapping = true;
            textboxHomes.Add(aux);
            // textboxHome = aux;
        }
    }

    void OnTriggerExit2D(Collider2D collision)
    {
        TextboxHome aux = collision.GetComponent<TextboxHome>();
        textboxHomes.Remove(aux);
        // if (aux == textboxHome)
        // {
        //     isOverlapping = false;
        //     // textboxHome = null;
        // }
    }

    public void GetOut()
    {
        connected = false;
        textboxHome.RemoveTextbox(this);
        moveBehaviour.enabled = true;
        
    }

    public void OnMouseClick()
    {
        // clicking a connected textbox
        if (textboxHome != null) 
        {
            connected = false;
            textboxHome.RemoveTextbox(this);
        }
        // clicking any textbox
        if (moveBehaviour != null) 
        {
            moveBehaviour.enabled = false;
        }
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

    TextboxHome GetClosest()
    {
        TextboxHome closest = textboxHomes[0];
        foreach (TextboxHome th in textboxHomes)
        {
            if (Vector2.Distance(th.transform.position, transform.position) < Vector2.Distance(closest.transform.position, transform.position))
            {
                closest = th;
            }
        }
        return closest;
    }

    public void OnMouseRelease()
    {
        // If it's overlapping over its home, then snap
        bool willMoveFlag = true;
        if (isDragging && textboxHomes.Count >=1)
        {
            connected = true;
            textboxHome = GetClosest();
            textboxHome.SetTextbox(this);
            willMoveFlag = false;
            transform.position = textboxHome.transform.position;
        }
        isDragging = false;
        if (moveBehaviour != null && willMoveFlag) 
        {
            moveBehaviour.enabled = true;
        }
        
    }
}
