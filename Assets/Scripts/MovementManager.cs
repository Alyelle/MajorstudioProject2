using UnityEngine;

// Put all the movement logic in this script, other scripts can reference this to request movements.
[RequireComponent(typeof(Rigidbody2D))]
public class MovementManager : MonoBehaviour
{
    private Vector3 velocity;
    private Vector2 accumulatedForce;
    [SerializeField] private float maximumSpeed = 800f;

    private const float top = 5.4f;
    private const float bottom = -5.4f;
    private const float left = -9.6f;
    private const float right = 9.6f;

    private Rigidbody2D rb;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.bodyType = RigidbodyType2D.Kinematic;
    }

    public void SetVelocity(Vector2 newVelocity)
    {
        velocity = Vector3.ClampMagnitude(newVelocity, maximumSpeed);
    }

    public void AddForce(Vector2 force)
    {
        if (isActiveAndEnabled)
        {
            accumulatedForce += force;
        }
    }

    // Update is called once per frame
    private void FixedUpdate()
    {
        float deltaTime = Time.fixedDeltaTime;
        velocity += (Vector3)(accumulatedForce * deltaTime);
        accumulatedForce = Vector2.zero;
        velocity = Vector3.ClampMagnitude(velocity, maximumSpeed);

        Vector3 testVelocity = velocity * deltaTime;
        Vector3 testNewPosition = transform.position + testVelocity;
        if ((testNewPosition.y > top) || testNewPosition.y < bottom) velocity.y *= -1;
        if ((testNewPosition.x < left) || testNewPosition.x > right) velocity.x *= -1;
        rb.MovePosition(transform.position + velocity * deltaTime);
    }

    private void OnDisable()
    {
        accumulatedForce = Vector2.zero;
    }
}
