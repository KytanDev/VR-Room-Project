using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class DeformationHammer : MonoBehaviour
{
    [Header("Hammer Head")]
    [SerializeField] private Collider hammerHeadCollider;

    [Header("Impact Settings")]
    [Min(0.01f)] public float minimumImpactSpeed = 0.4f;
    [Min(0.1f)] public float speedForMaxPoints = 2.5f;
    [Min(0.05f)] public float impactCooldown = 0.2f;
    [Range(0f, 1f)] public float minimumAlignment = 0.1f;

    private float nextImpactTime;

    private void OnCollisionEnter(Collision collision)
    {
        if (Time.time < nextImpactTime) return;

        MetalWorkpiece metal =
            collision.collider.GetComponentInParent<MetalWorkpiece>();

        if (metal == null || metal.IsFinished) return;

        float speed = collision.relativeVelocity.magnitude;
        if (speed < minimumImpactSpeed) return;

        foreach (ContactPoint contact in collision.contacts)
        {
            // Only the striking face of the hammer should register.
            if (hammerHeadCollider != null &&
                contact.thisCollider != hammerHeadCollider)
                continue;

            // Magnitude of normal speed; glancing blows contribute less.
            // Absolute value is used because Unity's contact-normal orientation
            // depends on which collider is receiving the callback.
            float alignment = Mathf.Abs(Vector3.Dot(
                collision.relativeVelocity / speed, contact.normal));

            if (alignment < minimumAlignment) continue;

            float normalSpeed = speed * alignment;
            float power01 = Mathf.InverseLerp(
                minimumImpactSpeed,
                Mathf.Max(speedForMaxPoints, minimumImpactSpeed + 0.01f),
                normalSpeed);

            int points = Mathf.Clamp(Mathf.RoundToInt(1f + power01 * 9f), 1, 10);

            nextImpactTime = Time.time + impactCooldown;
            bool accepted = metal.RegisterImpact(points);
            HammerImpactPopup.Spawn(contact.point, points, !accepted);
            return;
        }
    }
}
