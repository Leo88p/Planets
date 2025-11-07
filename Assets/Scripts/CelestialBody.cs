using UnityEngine;

public class CelestialBody : MonoBehaviour
{
    public bool isSun;
    public bool isShip;
    public float rotationSpeed;
    [HideInInspector] public Rigidbody body;
    [HideInInspector] public Vector3 initialPosition;
    [HideInInspector] public Vector3 initialVelocity;
    void Awake()
    {
        body = GetComponent<Rigidbody>();
        body.angularVelocity = new Vector3(0, -rotationSpeed, 0);
        initialPosition = body.position;
    }

    void FixedUpdate() // Use FixedUpdate for physics calculations
    {
    }
}
