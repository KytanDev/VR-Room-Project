using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

// Open-top bin with a trigger. Drop a fully assembled sword inside to score.
[RequireComponent(typeof(BoxCollider), typeof(Rigidbody))]
public class DoneBin : MonoBehaviour
{
    public MetalWorkpiece workpiece;
    public BlacksmithHandleSocket handleSocket;
    public WeaponScoring scoring;

    [Header("Optional completion effects")]
    public AudioSource audioSource;
    public AudioClip deliveryClip;
    public ParticleSystem celebrationPrefab;

    private bool delivered;

    private void Awake()
    {
        GetComponent<BoxCollider>().isTrigger = true;
        Rigidbody rb = GetComponent<Rigidbody>();
        rb.isKinematic = true;
        rb.useGravity = false;
    }

    private void OnTriggerEnter(Collider other) => TryDeliver(other);
    private void OnTriggerStay(Collider other) => TryDeliver(other);

    private void TryDeliver(Collider other)
    {
        if (delivered || workpiece == null || scoring == null || handleSocket == null) return;
        // Only the blade's main collider counts; the child handle socket trigger
        // must not score while the actual sword is still outside the bin.
        if (other != workpiece.GetComponent<Collider>()) return;
        if (!workpiece.IsFinished || !handleSocket.IsHandleAttached) return;

        XRGrabInteractable grab = workpiece.GetComponent<XRGrabInteractable>();
        if (grab != null && grab.isSelected) return; // Must actually release it.

        if (!scoring.CalculateScore()) return;
        delivered = true;
        if (audioSource != null && deliveryClip != null)
            audioSource.PlayOneShot(deliveryClip);
        if (celebrationPrefab != null)
        {
            ParticleSystem fx = Instantiate(celebrationPrefab, transform.position, Quaternion.identity);
            fx.Play();
            Destroy(fx.gameObject, 5f);
        }
        Debug.Log("DoneBin accepted the finished sword. NEXT ORDER unlocked.");
    }
}
