using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit.Interactables;
using UnityEngine.XR.Interaction.Toolkit.Interactors;

[RequireComponent(typeof(Rigidbody))]
public class DeformationHammer : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Collider hammerHeadCollider;
    [SerializeField] private XRGrabInteractable grab;

    [Header("Impact scoring")]
    [Min(0.01f)] public float minimumImpactSpeed = 0.4f;
    [Min(0.1f)] public float speedForMaxPoints = 2.5f;
    [Min(0.1f)] public float impactCooldown = 0.35f;
    [Range(0f, 1f)] public float minimumAlignment = 0.1f;
    [Min(0.05f)] public float rearmDistance = 0.14f;

    [Header("Optional audio / sparks")]
    public AudioSource impactAudioSource;
    public AudioClip[] metalStrikeClips;
    public AudioClip coldStrikeClip;
    public ParticleSystem sparksPrefab;
    [Min(0.1f)] public float sparkLifetime = 2f;

    [Header("Optional haptics")]
    [Range(0f, 1f)] public float minimumHaptic = 0.18f;
    [Range(0f, 1f)] public float maximumHaptic = 0.8f;

    private float nextImpactTime;
    private bool armed = true;
    private MetalWorkpiece lastMetal;
    private Vector3 previousHeadPosition;
    private Vector3 measuredHeadVelocity;
    private bool hasPreviousHeadPosition;

    private void Awake()
    {
        if (grab == null) grab = GetComponent<XRGrabInteractable>();
    }

    private void FixedUpdate()
    {
        if (hammerHeadCollider == null) return;
        Vector3 headPosition = hammerHeadCollider.bounds.center;
        if (hasPreviousHeadPosition)
            measuredHeadVelocity = (headPosition - previousHeadPosition) / Time.fixedDeltaTime;
        previousHeadPosition = headPosition;
        hasPreviousHeadPosition = true;

        if (!armed && lastMetal != null && Time.time >= nextImpactTime)
        {
            Collider metalCollider = lastMetal.GetComponent<Collider>();
            if (metalCollider == null ||
                Vector3.Distance(headPosition, metalCollider.ClosestPoint(headPosition)) >= rearmDistance)
            {
                armed = true;
                lastMetal = null;
            }
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (!armed || Time.time < nextImpactTime) return;
        MetalWorkpiece metal = collision.collider.GetComponentInParent<MetalWorkpiece>();
        if (metal == null || metal.IsFinished) return;

        foreach (ContactPoint contact in collision.contacts)
        {
            if (hammerHeadCollider != null && contact.thisCollider != hammerHeadCollider)
                continue;

            Vector3 relative = collision.relativeVelocity;
            Rigidbody metalBody = metal.GetComponent<Rigidbody>();
            Vector3 sampled = measuredHeadVelocity -
                              (metalBody != null ? metalBody.GetPointVelocity(contact.point) : Vector3.zero);
            // Kinematic hand movement can have a more useful sampled velocity.
            if (sampled.sqrMagnitude > relative.sqrMagnitude) relative = sampled;

            float speed = relative.magnitude;
            if (speed < minimumImpactSpeed) continue;
            float alignment = Mathf.Abs(Vector3.Dot(relative / speed, contact.normal));
            if (alignment < minimumAlignment) continue;

            float normalSpeed = speed * alignment;
            float strength01 = Mathf.InverseLerp(minimumImpactSpeed,
                Mathf.Max(speedForMaxPoints, minimumImpactSpeed + 0.01f), normalSpeed);
            int points = Mathf.Clamp(Mathf.RoundToInt(1f + strength01 * 9f), 1, 10);

            // One registered hit per real swing: require both a cooldown AND a lift-away.
            armed = false;
            lastMetal = metal;
            nextImpactTime = Time.time + impactCooldown;

            bool accepted = metal.RegisterImpact(points);
            HammerImpactPopup.Spawn(contact.point, points, !accepted);
            PlayFeedback(contact, points, accepted);
            return;
        }
    }

    private void PlayFeedback(ContactPoint contact, int points, bool accepted)
    {
        if (impactAudioSource != null)
        {
            AudioClip clip = null;
            if (!accepted) clip = coldStrikeClip;
            else if (metalStrikeClips != null && metalStrikeClips.Length > 0)
                clip = metalStrikeClips[Random.Range(0, metalStrikeClips.Length)];
            if (clip != null)
            {
                impactAudioSource.pitch = Random.Range(0.92f, 1.08f);
                impactAudioSource.PlayOneShot(clip, Mathf.Lerp(0.55f, 1f, points / 10f));
            }
        }

        if (accepted && sparksPrefab != null)
        {
            ParticleSystem sparks = Instantiate(sparksPrefab, contact.point,
                Quaternion.FromToRotation(Vector3.up, contact.normal));
            sparks.Play();
            Destroy(sparks.gameObject, sparkLifetime);
        }

        if (grab == null) return;
        foreach (var interactor in grab.interactorsSelecting)
        {
            if (interactor is XRBaseInputInteractor controller)
                controller.SendHapticImpulse(Mathf.Lerp(minimumHaptic, maximumHaptic, points / 10f),
                    Mathf.Lerp(0.04f, 0.11f, points / 10f));
        }
    }
}
