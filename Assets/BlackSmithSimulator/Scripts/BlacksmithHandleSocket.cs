using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactors;

// Attaching the handle assembles the weapon. Only the DoneBin awards a score.
public class BlacksmithHandleSocket : MonoBehaviour
{
    [SerializeField] private MetalWorkpiece workpiece;
    [SerializeField] private XRSocketInteractor socket;
    private Collider[] ignoredBladeColliders;
    private Collider[] ignoredHandleColliders;

    public bool IsHandleAttached => socket != null && socket.hasSelection &&
                                    workpiece != null && workpiece.IsFinished;

    private void Awake()
    {
        if (socket == null) socket = GetComponent<XRSocketInteractor>();
        if (workpiece == null) workpiece = GetComponentInParent<MetalWorkpiece>();
    }

    private void OnEnable()
    {
        if (socket != null)
        {
            socket.selectEntered.AddListener(OnHandleAttached);
            socket.selectExited.AddListener(OnHandleRemoved);
        }
    }

    private void OnDisable()
    {
        if (socket != null)
        {
            socket.selectEntered.RemoveListener(OnHandleAttached);
            socket.selectExited.RemoveListener(OnHandleRemoved);
        }
        RestoreCollisions();
    }

    private void Start()
    {
        if (socket != null) socket.socketActive = false;
    }

    private void Update()
    {
        if (socket != null && workpiece != null)
            socket.socketActive = workpiece.IsFinished;
    }

    private void OnHandleAttached(SelectEnterEventArgs args)
    {
        if (workpiece == null || !workpiece.IsFinished) return;
        Component handleComponent = args.interactableObject as Component;
        if (handleComponent == null) return;
        WeaponHandle handle = handleComponent.GetComponent<WeaponHandle>();
        if (handle == null) return;

        // A socketed handle must not push the blade Rigidbody sideways.
        ignoredBladeColliders = workpiece.GetComponentsInChildren<Collider>();
        ignoredHandleColliders = handle.GetComponentsInChildren<Collider>();
        foreach (Collider blade in ignoredBladeColliders)
            foreach (Collider grip in ignoredHandleColliders)
                if (blade != null && grip != null && blade != grip)
                    Physics.IgnoreCollision(blade, grip, true);

        Debug.Log("Handle attached. Deliver the sword to the DoneBin to score it.");
    }

    private void OnHandleRemoved(SelectExitEventArgs args) => RestoreCollisions();

    private void RestoreCollisions()
    {
        if (ignoredBladeColliders != null && ignoredHandleColliders != null)
            foreach (Collider blade in ignoredBladeColliders)
                foreach (Collider grip in ignoredHandleColliders)
                    if (blade != null && grip != null && blade != grip)
                        Physics.IgnoreCollision(blade, grip, false);
        ignoredBladeColliders = null;
        ignoredHandleColliders = null;
    }
}
