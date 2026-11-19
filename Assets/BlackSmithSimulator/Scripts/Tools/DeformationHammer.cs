
using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class DeformationHammer : MonoBehaviour
{
    [Header("Hammer Head")]
    [SerializeField] private Collider hammerHeadCollider;

    [Header("Impact Settings")]
    public float minimumImpactSpeed = 0.4f;
    public float forceMultiplier = 0.0025f;
    public float maxIndentPerHit = 0.005f;
    public float impactCooldown = 0.08f;

    [Header("Smoothing")]
    [Range(0f, 1f)]
    public float smoothingStrength = 0.12f;

    public float smoothingRadiusMultiplier = 1.2f;

    private float nextImpactTime;

    private void OnCollisionEnter(Collision collision)
    {
        if (Time.time < nextImpactTime)
            return;

        DeformableMetal metal =
            collision.collider.GetComponentInParent<DeformableMetal>();

        if (metal == null)
            return;

        for (int i = 0; i < collision.contactCount; i++)
        {
            ContactPoint contact = collision.GetContact(i);

            // Only the hammer head should deform metal.
            if (hammerHeadCollider != null &&
                contact.thisCollider != hammerHeadCollider)
                continue;

            Vector3 normal = contact.normal;
            Vector3 outward =
                contact.point - metal.transform.position;

            if (Vector3.Dot(normal, outward) < 0f)
                normal = -normal;

            // Ignore sideways/glancing movement.
            float speed = Mathf.Abs(Vector3.Dot(
                collision.relativeVelocity, normal));

            if (speed < minimumImpactSpeed)
                return;

            float indent = Mathf.Min(
                (speed - minimumImpactSpeed) * forceMultiplier,
                maxIndentPerHit
            );

            if (indent <= 0f)
                return;

            // Apply a small, controlled dent.
            metal.ApplyBrush(
                contact.point,
                normal,
                metal.impactRadius,
                indent,
                DeformableMetal.BrushMode.Push
            );

            // Gently smooth the affected surface.
            if (smoothingStrength > 0f)
            {
                metal.ApplyBrush(
                    contact.point,
                    normal,
                    metal.impactRadius * smoothingRadiusMultiplier,
                    smoothingStrength,
                    DeformableMetal.BrushMode.Smooth
                );
            }

            nextImpactTime = Time.time + impactCooldown;
            return;
        }
    }
}
