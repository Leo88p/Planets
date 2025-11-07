using UnityEngine;
using System.Collections.Generic;
using System.Linq;

public class GravitationalManager : MonoBehaviour
{

    List<CelestialBody> celestialBodies = new List<CelestialBody>();
    public float gravitationalConstant = 0.0001f;
    public bool setupInitialOrbits = true;
    public bool enableGravity = true;

    void Start()
    {

        celestialBodies = FindObjectsByType<CelestialBody>(FindObjectsSortMode.None).OrderByDescending(c => c.isSun).ToList();

        if (setupInitialOrbits)
        {
            SetupInitialOrbits();
        }
    }

    void FixedUpdate()
    {
        if (!enableGravity || celestialBodies.Count < 2) return;

        // Reset velocities if we're setting up orbits each frame (optional)
        // Otherwise, just apply gravitational forces

        // Apply gravitational forces between all pairs
        for (int i = 0; i < celestialBodies.Count; i++)
        {
            for (int j = i + 1; j < celestialBodies.Count; j++)
            {
                ApplyGravitationalForce(celestialBodies[i].body, celestialBodies[j].body);
            }
        }
    }

    void ApplyGravitationalForce(Rigidbody body1, Rigidbody body2)
    {
        if (body1 == null || body2 == null) return;

        Vector3 direction = body2.position - body1.position;
        float distance = direction.magnitude;

        // Avoid extreme forces at very close distances
        if (distance < 0.1f) return;

        float forceMagnitude = gravitationalConstant * body1.mass * body2.mass / (distance * distance);
        Vector3 force = forceMagnitude * direction.normalized;

        body1.AddForce(force, ForceMode.Force);
        body2.AddForce(-force, ForceMode.Force);
    }

    void SetupInitialOrbits()
    {
        if (celestialBodies.Count < 2) return;

        // For simplicity, we'll set up orbits assuming the first body is the "primary"
        // and others orbit around it. For more complex multi-body systems, you'd need
        // a more sophisticated approach.

        Rigidbody primaryBody = celestialBodies[0].body;
        if (primaryBody == null) return;

        for (int i = 1; i < celestialBodies.Count; i++)
        {
            Rigidbody orbitingBody = celestialBodies[i].body;
            if (orbitingBody == null) continue;

            Vector3 direction = orbitingBody.position - primaryBody.position;
            float distance = direction.magnitude;

            if (distance < 0.1f) continue;

            // Calculate orbital speed for circular orbit around primary
            float orbitalSpeed = Mathf.Sqrt(gravitationalConstant * primaryBody.mass / distance);

            // Get perpendicular direction for orbital velocity
            Vector3 perpendicular = Vector3.Cross(direction.normalized, Vector3.up);
            if (perpendicular.magnitude < 0.1f)
            {
                perpendicular = Vector3.Cross(direction.normalized, Vector3.forward);
            }
            perpendicular = perpendicular.normalized;

            // Set velocities
            // Primary body gets a small counter-velocity for momentum conservation
            float totalMass = primaryBody.mass + orbitingBody.mass;
            Vector3 primaryVelocity = (orbitingBody.mass / totalMass) * orbitalSpeed * -perpendicular;
            Vector3 orbitingVelocity = (primaryBody.mass / totalMass) * orbitalSpeed * perpendicular;

            primaryBody.linearVelocity += primaryVelocity;
            orbitingBody.linearVelocity = orbitingVelocity;
            celestialBodies[i].initialVelocity = orbitingVelocity;
        }
    }
}
