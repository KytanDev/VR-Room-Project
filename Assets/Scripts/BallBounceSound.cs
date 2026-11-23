using UnityEngine;

public class BallBounceSound : MonoBehaviour
{
    [SerializeField] AudioSource audioSource;
    [SerializeField] AudioClip clip;
    [SerializeField] Rigidbody rb;

    private void Start()
    {
        audioSource = GetComponent<AudioSource>();
        rb = GetComponent<Rigidbody>();
    }

    private void OnCollisionEnter(Collision collision)
    {
        audioSource.pitch = rb.linearVelocity.magnitude;
        audioSource.PlayOneShot(clip);
    }
}
