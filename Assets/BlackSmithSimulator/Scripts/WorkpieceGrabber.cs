
using UnityEngine;
using UnityEngine.InputSystem;

public class WorkpieceGrabber : MonoBehaviour
{
    [Header("References")]
    public Camera playerCamera;
    public MouseSculptController sculptController;

    [Header("Holding")]
    public float pickupRange = 5f;
    public float holdDistance = 1.5f;
    public float minDistance = 0.4f;
    public float maxDistance = 4f;

    [Header("Rotation")]
    public float rotationSpeed = 0.35f;

    private MetalWorkpiece heldMetal;
    private bool rotating;
    private Vector2 previousMousePosition;

    private void Start()
    {
        if (playerCamera == null)
            playerCamera = Camera.main;
    }

    private void Update()
    {
        Keyboard keyboard = Keyboard.current;
        Mouse mouse = Mouse.current;

        if (keyboard == null || mouse == null ||
            playerCamera == null)
            return;

        // G toggles pickup and release.
        if (keyboard.gKey.wasPressedThisFrame)
        {
            if (heldMetal == null)
                TryPickup(mouse.position.ReadValue());
            else
                Drop();
        }

        if (heldMetal == null)
            return;

        // Scroll to move the object closer or farther away.
        float scroll = mouse.scroll.ReadValue().y;

        if (Mathf.Abs(scroll) > 0.01f)
        {
            holdDistance -= Mathf.Sign(scroll) * 0.15f;
            holdDistance = Mathf.Clamp(
                holdDistance, minDistance, maxDistance);
        }

        // Position the billet in front of the camera.
        Vector3 targetPosition =
            playerCamera.transform.position +
            playerCamera.transform.forward * holdDistance;

        heldMetal.transform.position = targetPosition;

        // Rotate while holding right mouse.
        Vector2 mousePosition = mouse.position.ReadValue();

        if (mouse.rightButton.isPressed)
        {
            if (rotating)
            {
                Vector2 delta =
                    mousePosition - previousMousePosition;

                heldMetal.transform.Rotate(
                    playerCamera.transform.up,
                    -delta.x * rotationSpeed,
                    Space.World);

                heldMetal.transform.Rotate(
                    playerCamera.transform.right,
                    delta.y * rotationSpeed,
                    Space.World);
            }

            rotating = true;
        }
        else
        {
            rotating = false;
        }

        previousMousePosition = mousePosition;

        // Quick flip and roll.
        if (keyboard.fKey.wasPressedThisFrame)
            heldMetal.transform.Rotate(
                playerCamera.transform.right,
                180f, Space.World);

        if (keyboard.qKey.wasPressedThisFrame)
            heldMetal.transform.Rotate(
                playerCamera.transform.forward,
                90f, Space.World);

        if (keyboard.eKey.wasPressedThisFrame)
            heldMetal.transform.Rotate(
                playerCamera.transform.forward,
                -90f, Space.World);

        Physics.SyncTransforms();
    }

    private void TryPickup(Vector2 mousePosition)
    {
        Ray ray = playerCamera.ScreenPointToRay(mousePosition);

        if (!Physics.Raycast(ray, out RaycastHit hit, pickupRange))
            return;

        MetalWorkpiece metal =
            hit.collider.GetComponentInParent<MetalWorkpiece>();

        if (metal == null)
            return;

        heldMetal = metal;

        holdDistance = Vector3.Distance(
            playerCamera.transform.position,
            heldMetal.transform.position);

        holdDistance = Mathf.Clamp(
            holdDistance, minDistance, maxDistance);

        rotating = false;

        // Prevent sculpting and grabbing from fighting.
        if (sculptController != null)
            sculptController.enabled = false;
    }

    private void Drop()
    {
        heldMetal = null;
        rotating = false;

        if (sculptController != null)
            sculptController.enabled = true;
    }

    private void OnDisable()
    {
        if (heldMetal != null)
            Drop();
    }
}
