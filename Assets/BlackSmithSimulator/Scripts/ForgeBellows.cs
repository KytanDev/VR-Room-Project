
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

[RequireComponent(typeof(XRGrabInteractable))]
public class ForgeBellows : MonoBehaviour
{
    [SerializeField] private ForgeHeating forge;

    private XRGrabInteractable grab;

    private void Awake()
    {
        grab = GetComponent<XRGrabInteractable>();
    }

    private void OnEnable()
    {
        grab.selectEntered.AddListener(OnGrabbed);
        grab.selectExited.AddListener(OnReleased);
    }

    private void OnDisable()
    {
        grab.selectEntered.RemoveListener(OnGrabbed);
        grab.selectExited.RemoveListener(OnReleased);

        if (forge != null)
            forge.SetBellowsActive(false);
    }

    private void OnGrabbed(SelectEnterEventArgs args)
    {
        if (forge != null)
            forge.SetBellowsActive(true);
    }

    private void OnReleased(SelectExitEventArgs args)
    {
        if (forge != null)
            forge.SetBellowsActive(false);
    }
}
