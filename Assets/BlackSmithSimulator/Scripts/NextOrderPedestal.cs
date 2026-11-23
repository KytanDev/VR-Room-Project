using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

// A physical VR backup for the Canvas button. Select with your controller grip.
[RequireComponent(typeof(XRSimpleInteractable))]
public class NextOrderPedestal : MonoBehaviour
{
    public BlacksmithOrderManager orders;
    private XRSimpleInteractable interactable;

    private void Awake() => interactable = GetComponent<XRSimpleInteractable>();
    private void OnEnable() => interactable.selectEntered.AddListener(OnSelected);
    private void OnDisable() => interactable.selectEntered.RemoveListener(OnSelected);

    private void OnSelected(SelectEnterEventArgs args)
    {
        if (orders != null) orders.NextOrder();
    }
}
