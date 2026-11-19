using UnityEngine;

// OPTIONAL: keep this disabled tonight if testing with the mouse sculpt controller.
// Can be re-enabled later for physical impacts.
[RequireComponent(typeof(Rigidbody))]
public class DeformationHammer : MonoBehaviour
{
    [Header("Impact Tuning")]
    [Min(0f)] public float forceMultiplier = 0.02f;
    [Min(0f)] public float minimumImpactSpeed = 0.5f;

    private void OnCollisionEnter(Collision collision)
    {
        Debug.Log("Hammer collision: " + collision.collider.name + " | Speed: " + collision.relativeVelocity.magnitude);

        DeformableMetal metal = collision.collider.GetComponentInParent<DeformableMetal>();
        if (metal == null || collision.contactCount == 0) return;

        float speed = collision.relativeVelocity.magnitude;
        if (speed < minimumImpactSpeed) return;

        ContactPoint contact = collision.GetContact(0);
        Vector3 normal = contact.normal;
        // Orient the normal from billet toward hammer, regardless of contact ordering.
        if (Vector3.Dot(normal, transform.position - contact.point) < 0f)
            normal = -normal;

        // A small one-shot indent per collision. Tune after mouse sculpting works.
        float amount = Mathf.Clamp(speed * forceMultiplier, 0.005f, 0.08f);
        metal.Deform(contact.point, normal, amount);
    }
}
