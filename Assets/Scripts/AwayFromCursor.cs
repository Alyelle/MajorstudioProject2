using System;
using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(MovementManager))]
public class AwayFromCursor : MonoBehaviour
{
    [Tooltip("The minimum distance from the cursor at which the force will be applied based on this instead of distance. ")]
    [SerializeField] private float minRange = 0.1f;
    [SerializeField] private float range = 5000f;
    [SerializeField] private float forceStrength = 100000f;
    // public delegate Vector2 Vector2Getter();
    [SerializeField] public Camera trueCamera;
    private MovementManager movement;
    private Canvas canvas;
    private RectTransform canvasRectTransform;

    private void Awake()
    {
        // Initiating Variables
        movement = GetComponent<MovementManager>();
        canvas = GetComponentInParent<Canvas>();
        if (canvas != null)
        {
            canvasRectTransform = canvas.transform as RectTransform;
        }
    }

    private void FixedUpdate()
    {
        // Conditions all needed for the function that gets mouse position
        if (!movement.isActiveAndEnabled)
        {
            return;
        }
        
        Mouse mouse = Mouse.current;
        if (mouse == null)
        {
            return;
        }
        if (canvasRectTransform == null)
        {
            return;
        }

        Camera eventCamera = trueCamera;
        if (eventCamera == null) eventCamera = Camera.main;

        // if (canvas.renderMode != RenderMode.ScreenSpaceOverlay)
        // {
        //     eventCamera = canvas.worldCamera;
        //     if (eventCamera == null)
        //     {
        //         eventCamera = Camera.main;
        //     }
        //     if (eventCamera == null)
        //     {
        //         return;
        //     }
        // }
        
        // Script uses its own reference to the device's mouse
        if (!RectTransformUtility.ScreenPointToWorldPointInRectangle(
                canvasRectTransform,
                mouse.position.ReadValue(),
                eventCamera,
                out Vector3 mouseWorldPosition))
        {
            return;
        }

        // mouseWorldPosition = GetCursorPos==null? mouseWorldPosition : GetCursorPos();
        
        Vector2 away = (Vector2)transform.position - (Vector2)mouseWorldPosition;
        float distance = away.magnitude;

        if (distance == 0f || distance > range)
        {
            return;
        }

        // Divide by distance so the repelling force gets weaker farther from the source.
        float force = forceStrength / Mathf.Max(distance, minRange);
        movement.AddForce(away.normalized * force);
    }
}
