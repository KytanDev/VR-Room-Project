
using UnityEngine;

[RequireComponent(typeof(MetalWorkpiece))]
public class WeaponAssembly : MonoBehaviour
{
    [Header("References")]
    public Transform handleAttachPoint;
    public Transform snapZone;
    public float snapDistance = 0.2f;

    [Header("State")]
    public bool isAssembled;

    private MetalWorkpiece workpiece;
    private WeaponHandle[] handles;

    private void Awake()
    {
        workpiece = GetComponent<MetalWorkpiece>();
        handles = FindObjectsOfType<WeaponHandle>();
    }

    private void Update()
    {
        if (isAssembled || !workpiece.IsFinished)
            return;

        if (handleAttachPoint == null || snapZone == null)
            return;

        foreach (WeaponHandle handle in handles)
        {
            if (handle == null || handle.IsHeld)
                continue;

            float distance = Vector3.Distance(
                handle.transform.position,
                snapZone.position);

            if (distance <= snapDistance)
            {
                AttachHandle(handle);
                break;
            }
        }
    }

    private void AttachHandle(WeaponHandle handle)
    {
        isAssembled = true;

        Rigidbody rb = handle.GetComponent<Rigidbody>();

        if (rb != null)
        {
            rb.linearVelocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
            rb.isKinematic = true;
        }

        if (handle.grabInteractable != null)
            handle.grabInteractable.enabled = false;

        foreach (Collider col in handle.GetComponentsInChildren<Collider>())
            col.enabled = false;

        handle.transform.SetParent(handleAttachPoint, false);
        handle.transform.localPosition = Vector3.zero;
        handle.transform.localRotation = Quaternion.identity;

        Debug.Log("Weapon assembly complete!");

        // Legacy manual assembly is not used in the current scene.
        // Scoring is intentionally handled ONLY by DoneBin.
        Debug.Log("Deliver the assembled sword to the DoneBin for scoring.");
    }
}
