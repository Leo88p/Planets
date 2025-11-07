using UnityEditor.ShaderGraph;
using UnityEngine;

public class Ship : MonoBehaviour
{
    private ShipControls controls;
    public float forceImpact = 500f;
    private Vector3 applyForceInput;
    private CelestialBody celestialBody;
    private Rigidbody body;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        controls = new ShipControls();
        body = GetComponent<Rigidbody>();
        celestialBody = GetComponent<CelestialBody>();

        // Move bindings
        controls.Ship.ApplyForce.performed += ctx => applyForceInput = ctx.ReadValue<Vector3>();
        controls.Ship.ApplyForce.canceled += ctx => applyForceInput = Vector3.zero;
    }

    private void OnEnable() => controls.Enable();
    private void OnDisable() => controls.Disable();

    // Update is called once per frame
    void FixedUpdate()
    {
        Camera.main.transform.position = new Vector3(transform.position.x, transform.position.y, transform.position.z) - transform.forward;
        HandleForce();
    }
    void HandleForce()
    {
        Vector3 forward = Vector3.forward;
        Vector3 right = Vector3.right;
        Vector3 up = Vector3.up;
        Vector3 force = forceImpact * Time.deltaTime * (forward * applyForceInput.z + right * applyForceInput.x + up * applyForceInput.y);
        if (force == Vector3.zero)
        {
            body.linearVelocity = Vector3.Lerp(body.linearVelocity, celestialBody.initialVelocity, Time.deltaTime);
        }
        else
        {
            body.AddForce(force);
        }
    }
}
