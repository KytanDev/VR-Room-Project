
using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class DeformationHammer : MonoBehaviour
{
    [Header("Hammer Head")]
    [SerializeField] private Collider hammerHeadCollider;

    [Header("Impact Settings")]
    public float minimumImpactSpeed = 0.4f;
    public float impactCooldown = 0.25f;

    private float nextImpactTime;

    private void OnCollisionEnter(Collision collision)
    {
        if (Time.time < nextImpactTime)
            return;

        MetalWorkpiece metal =
            collision.collider.GetComponentInParent<MetalWorkpiece>();

        if (metal == null)
            return;

        foreach (ContactPoint contact in collision.contacts)
        {
            if (hammerHeadCollider != null &&
                contact.thisCollider != hammerHeadCollider)
                continue;

            float speed = collision.relativeVelocity.magnitude;

            if (speed < minimumImpactSpeed)
                return;

            nextImpactTime = Time.time + impactCooldown;

            metal.RegisterHit();
            return;
        }
    }
}
