using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;
using UnityEngine.XR.Interaction.Toolkit.Interactors;

// A fixed VR lever. Unlike XRGrabInteractable, XRSimpleInteractable
// never moves the whole device. Only the visual lever pivot rotates.
[RequireComponent(typeof(XRSimpleInteractable))]
public class ForgeBellowsLever : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private ForgeHeating forge;
    [SerializeField] private Transform leverPivot;

    [Header("Lever Movement")]
    [SerializeField, Min(0.05f)] private float downwardHandTravel = 0.22f;
    [SerializeField, Range(5f, 90f)] private float maxRotation = 55f;
    [SerializeField, Range(0.1f, 1f)] private float airflowThreshold = 0.45f;
    [SerializeField, Min(0.1f)] private float movementSpeed = 12f;
    [SerializeField, Min(0.1f)] private float returnSpeed = 4f;

    [Header("One Pulse Per Full Downstroke")]
    [SerializeField, Range(0f, 1f)] private float pulseAt = 0.85f;
    [SerializeField, Range(0f, 1f)] private float hapticStrength = 0.35f;
    [SerializeField, Min(0f)] private float hapticDuration = 0.09f;

    private XRSimpleInteractable interactable;
    private IXRSelectInteractor selectingHand;
    private Vector3 handStartPosition;
    private Quaternion initialPivotRotation;
    private float push01;
    private bool fullStrokePulsed;

    private void Awake()
    {
        interactable = GetComponent<XRSimpleInteractable>();
        if (leverPivot != null)
            initialPivotRotation = leverPivot.localRotation;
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
        if (forge != null)
            forge.SetBellowsActive(false);
    }

    private void OnGrab(SelectEnterEventArgs args)
    {
        selectingHand = args.interactorObject;
        handStartPosition = selectingHand.transform.position;
        fullStrokePulsed = false;
    }

    private void OnRelease(SelectExitEventArgs args)
    {
        selectingHand = null;
        fullStrokePulsed = false;
        if (forge != null)
            forge.SetBellowsActive(false);
    }

    private void Update()
    {
        float desiredPush = 0f;
        if (selectingHand != null)
        {
            // Project controller displacement onto the station's up axis.
            // Moving your hand DOWN pushes the lever down.
            float downDistance = Vector3.Dot(
                handStartPosition - selectingHand.transform.position,
                transform.up);
            desiredPush = Mathf.Clamp01(downDistance / downwardHandTravel);
        }

        float rate = selectingHand != null ? movementSpeed : returnSpeed;
        push01 = Mathf.MoveTowards(push01, desiredPush, rate * Time.deltaTime);

        if (leverPivot != null)
            leverPivot.localRotation = initialPivotRotation *
                Quaternion.AngleAxis(push01 * maxRotation, Vector3.right);

        bool pumping = selectingHand != null && push01 >= airflowThreshold;
        if (forge != null && forge.bellowsActive != pumping)
            forge.SetBellowsActive(pumping);

        if (selectingHand != null && push01 >= pulseAt && !fullStrokePulsed)
        {
            fullStrokePulsed = true;
            if (selectingHand is XRBaseInputInteractor controller)
                controller.SendHapticImpulse(hapticStrength, hapticDuration);
        }
        else if (push01 < 0.2f)
        {
            fullStrokePulsed = false;
        }
    }
}
