using System;
using UnityEngine;

// [RequireComponent(typeof(RectTransform))]
// [RequireComponent(typeof(BoxCollider2D))]
[RequireComponent(typeof(Rigidbody2D))]


// This sets the DVD behaviour. 
// NOTE: This is disabled/enabled OUTSIDE the class (in the Textbox behaviour) when the player clicks this.
public class DVDBounce : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public float minSpeed;
    public float maxSpeed;
    Vector3 velocity;
    // float top = 1080/2;
    // float bottom = -1080/2;
    // float left = -1920/2;
    // float right = 1920/2;

        float top = 1080;
    float bottom = 0;
    float left = 0;
    float right = 1920;

    Rigidbody2D rb;
    // NOTE: This is EXTREMELY hardcoded
    void Start()
    {
        // SO MANY CASTINGS WHYYYY
        float angle = UnityEngine.Random.Range((float)-Math.PI, (float) Math.PI);
        Vector2 dir = (float) Math.Sin(angle) * Vector2.up + (float) Math.Cos(angle) * Vector2.left;
        velocity = dir * UnityEngine.Random.Range(minSpeed, maxSpeed);
        print("vel: " + velocity);

        rb = GetComponent<Rigidbody2D>();
        rb.bodyType = RigidbodyType2D.Kinematic;


    }

    // Update is called once per frame
    void FixedUpdate()
    {

        // transform.position += velocity * Time.fixedDeltaTime;
        // if ((transform.position.y > top) || transform.position.y < bottom) velocity *= new Vector2(0, -1);
        // if ((transform.position.x < left) || transform.position.x > right) velocity *= new Vector2(-1, 0);

        Vector3 testVel = velocity * Time.fixedDeltaTime;
        Vector3 testNewPos = transform.position + testVel;
        if ((testNewPos.y > top) || testNewPos.y < bottom) velocity *= new Vector2(0, -1);
        if ((testNewPos.x < left) || testNewPos.x > right) velocity *= new Vector2(-1, 0);
        rb.MovePosition(transform.position + velocity * Time.fixedDeltaTime);
    }
}
