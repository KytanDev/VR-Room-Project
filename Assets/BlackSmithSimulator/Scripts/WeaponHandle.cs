using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

[RequireComponent(typeof(Rigidbody))]
public class WeaponHandle : MonoBehaviour
{
    public XRGrabInteractable grabInteractable;

    public bool IsHeld => grabInteractable != null && grabInteractable.isSelected;

    private void Awake()
    {
        if (grabInteractable == null)
        {
            grabInteractable = GetComponent<XRGrabInteractable>();
        }
    }
}
