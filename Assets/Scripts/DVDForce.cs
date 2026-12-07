using System;
using UnityEngine;

// Should be the same as the DVDBounce class, except moves using forces so that other scripts with force based movement can also exist
[RequireComponent(typeof(MovementManager))]
public class DVDForce : MonoBehaviour
{
    public float minSpeed;
    public float maxSpeed;

    private MovementManager movementManager;

    private void Awake()
    {
        movementManager = GetComponent<MovementManager>();
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void Start()
    {
        float angle = UnityEngine.Random.Range((float)-Math.PI, (float)Math.PI);
        Vector2 dir = (float)Math.Sin(angle) * Vector2.up + (float)Math.Cos(angle) * Vector2.left;
        Vector2 initialVelocity = dir * UnityEngine.Random.Range(minSpeed, maxSpeed);
        movementManager.SetVelocity(initialVelocity);
        print("vel: " + initialVelocity);
    }
}
