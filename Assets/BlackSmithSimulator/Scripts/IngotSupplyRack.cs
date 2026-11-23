using UnityEngine;

// Three identical visual ingots; selecting any one releases the SAME real workpiece.
// One functional sword per order, no duplicated scoring scripts or sockets.
public class IngotSupplyRack : MonoBehaviour
{
    public MetalWorkpiece workpiece;
    public IngotSelectionSlot[] slots;
    [Min(0f)] public float billetSpawnHeight = 0.14f;
    public bool HasChosen { get; private set; }

    private void Start()
    {
        if (workpiece != null) workpiece.gameObject.SetActive(false);
    }

    public void Choose(IngotSelectionSlot chosen)
    {
        if (HasChosen || workpiece == null || chosen == null) return;
        HasChosen = true;
        Rigidbody rb = workpiece.GetComponent<Rigidbody>();
        workpiece.transform.SetPositionAndRotation(
            chosen.transform.position + Vector3.up * billetSpawnHeight,
            chosen.transform.rotation);
        if (rb != null)
        {
            rb.linearVelocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
        }
        workpiece.gameObject.SetActive(true);
        foreach (IngotSelectionSlot slot in slots)
            if (slot != null) slot.MarkChosen(slot == chosen);
        Debug.Log("Ingot selected. Heat it in the forge.");
    }
}
