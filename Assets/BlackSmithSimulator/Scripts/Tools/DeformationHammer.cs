using UnityEngine;

// Attach this to the cylinder/hammer, needs a Rigidbody and Collider.
// On impact, sends contact position and impact strength to the DeformableMetal
[RequireComponent(typeof(Rigidbody))]
public class DeformationHammer : MonoBehaviour
{
    [Header("Impact Tuning")]
    [Min(0f)] public float forceMultiplier = 0.2f;
    [Min(0f)] public float minimumImpactSpeed = 0.5f;

    private void OnCollisionEnter(Collision collision)
    {
        // Only deform objects with metal component
        DeformableMetal metal = collision.collider.GetComponentInParent<DeformableMetal>();
        if (metal == null || collision.contactCount == 0) { return; }

        // Relative speed compares hammer movement to the surface it hit
        // For a stationary billet this is the hammer's impact speed (approx)
        float speed = collision.relativeVelocity.magnitude;
        if (speed < minimumImpactSpeed) {  return; }

        // Contact point comes from Unity's physics solver in World coordinates
        Vector3 impactPoint = collision.GetContact(0).point;
        
        // Tunable gameplay strength, not actual impact force
        float impactStrength = speed * forceMultiplier;
        metal.Deform(impactPoint, impactStrength);

        Debug.Log($"Hammer hit {metal.name} at {impactPoint}; " + $"relative speed={speed:F2}, strength={impactStrength:F2}");
    }
}
