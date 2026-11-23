using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;
using UnityEngine.XR.Interaction.Toolkit.Interactors;

// Fixed vertical pump. Grab its GripZone, push down, then raise your hand to reset.
// A stroke only adds airflow once, when the pump reaches the bottom.
[RequireComponent(typeof(XRSimpleInteractable))]
public class ForgeBellowsLever : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private ForgeHeating forge;
    [SerializeField] private Transform leverPivot;

    [Header("Pump Travel")]
    [SerializeField, Min(0.05f)] private float downwardHandTravel = 0.22f;
    [SerializeField, Min(0.01f)] private float visualTravel = 0.18f;
    [SerializeField, Range(0.5f, 1f)] private float strokeThreshold = 0.85f;
    [SerializeField, Range(0f, 0.5f)] private float resetThreshold = 0.2f;
    [SerializeField, Min(0.1f)] private float movementSpeed = 12f;
    [SerializeField, Min(0.1f)] private float returnSpeed = 4f;

    [Header("Optional feedback")]
    [SerializeField] private AudioSource pumpAudioSource;
    [SerializeField] private AudioClip[] pumpClips;
    [SerializeField] private ParticleSystem airPuffPrefab;
    [SerializeField] private Transform puffOrigin;
    [SerializeField, Range(0f, 1f)] private float hapticStrength = 0.35f;
    [SerializeField, Min(0f)] private float hapticDuration = 0.09f;

    private XRSimpleInteractable interactable;
    private IXRSelectInteractor selectingHand;
    private Vector3 handStartPosition;
    private Vector3 initialLocalPosition;
    private float push01;
    private bool strokeCounted;

    private void Awake()
    {
        interactable = GetComponent<XRSimpleInteractable>();
        if (leverPivot != null) initialLocalPosition = leverPivot.localPosition;
    }

    private void OnEnable()
    {
        interactable.selectEntered.AddListener(OnGrab);
        interactable.selectExited.AddListener(OnRelease);
    }

    private void OnDisable()
    {
        interactable.selectEntered.RemoveListener(OnGrab);
        interactable.selectExited.RemoveListener(OnRelease);
        selectingHand = null;
    }

    private void OnGrab(SelectEnterEventArgs args)
    {
        selectingHand = args.interactorObject;
        // Avoid a jump when grabbed partway down.
        handStartPosition = selectingHand.transform.position + transform.up * (push01 * downwardHandTravel);
    }

    private void OnRelease(SelectExitEventArgs args)
    {
        selectingHand = null;
    }

    private void Update()
    {
        float desired = 0f;
        if (selectingHand != null)
        {
            float down = Vector3.Dot(handStartPosition - selectingHand.transform.position, transform.up);
            desired = Mathf.Clamp01(down / downwardHandTravel);
        }

        float rate = selectingHand != null ? movementSpeed : returnSpeed;
        push01 = Mathf.MoveTowards(push01, desired, rate * Time.deltaTime);

        if (leverPivot != null)
        {
            // NO ROTATION: the pump slides down in its parent's local Y axis.
            leverPivot.localPosition = initialLocalPosition + Vector3.down * (push01 * visualTravel);
        }

        if (push01 <= resetThreshold) strokeCounted = false;
        if (selectingHand != null && !strokeCounted && push01 >= strokeThreshold)
        {
            strokeCounted = true;
            if (forge != null) forge.PumpBellows();
            PlayFeedback();
        }
    }

    private void PlayFeedback()
    {
        if (pumpAudioSource != null && pumpClips != null && pumpClips.Length > 0)
        {
            AudioClip clip = pumpClips[Random.Range(0, pumpClips.Length)];
            if (clip != null) pumpAudioSource.PlayOneShot(clip);
        }

        if (airPuffPrefab != null)
        {
            Transform origin = puffOrigin != null ? puffOrigin : transform;
            ParticleSystem puff = Instantiate(airPuffPrefab, origin.position, origin.rotation);
            puff.Play();
            Destroy(puff.gameObject, 3f);
        }

        if (selectingHand is XRBaseInputInteractor controller)
            controller.SendHapticImpulse(hapticStrength, hapticDuration);
    }
}
