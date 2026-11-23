using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

[RequireComponent(typeof(XRSimpleInteractable), typeof(Collider))]
public class IngotSelectionSlot : MonoBehaviour
{
    public IngotSupplyRack rack;
    private XRSimpleInteractable interactable;
    private Collider slotCollider;
    private bool chosen;

    private void Awake()
    {
        interactable = GetComponent<XRSimpleInteractable>();
        slotCollider = GetComponent<Collider>();
    }

    private void OnEnable()
    {
        interactable.selectEntered.AddListener(OnSelected);
        interactable.selectExited.AddListener(OnReleased);
    }

    private void OnDisable()
    {
        interactable.selectEntered.RemoveListener(OnSelected);
        interactable.selectExited.RemoveListener(OnReleased);
    }

    private void OnSelected(SelectEnterEventArgs args)
    {
        if (rack != null) rack.Choose(this);
    }

    public void MarkChosen(bool thisSlot)
    {
        chosen = thisSlot;
        if (thisSlot)
        {
            foreach (Renderer r in GetComponentsInChildren<Renderer>()) r.enabled = false;
        }
        else
        {
            // Other ingots remain on the shelf as decorative stock.
            interactable.enabled = false;
        }
    }

    private void OnReleased(SelectExitEventArgs args)
    {
        if (chosen && slotCollider != null) slotCollider.enabled = false;
        if (chosen) interactable.enabled = false;
    }
}
