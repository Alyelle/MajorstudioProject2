using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody2D))]
public class AwayFromCursor : MonoBehaviour
{
    [SerializeField] private float range = 5f;
    [SerializeField] private float forceStrength = 10f;

    private Rigidbody2D body;
    private Camera mainCamera;

    private void Awake()
    {
        body = GetComponent<Rigidbody2D>();
        mainCamera = Camera.main;
    }

    private void FixedUpdate()
    {
        Mouse mouse = Mouse.current;
        if (mouse == null || mainCamera == null)
        {
            return;
        }

        // Script uses its own reference to the device's mouse
        Vector3 mouseScreenPosition = mouse.position.ReadValue();
        mouseScreenPosition.z = transform.position.z - mainCamera.transform.position.z;
        Vector2 mouseWorldPosition = mainCamera.ScreenToWorldPoint(mouseScreenPosition);

        Vector2 away = (Vector2)transform.position - mouseWorldPosition;
        float distance = away.magnitude;

        if (distance == 0f || distance > range)
        {
            return;
        }

        // Divide by distance so the repelling force gets weaker farther from the source.
        float force = forceStrength / Mathf.Max(distance, 0.1f);
        body.AddForce(away.normalized * force);
    }
}
