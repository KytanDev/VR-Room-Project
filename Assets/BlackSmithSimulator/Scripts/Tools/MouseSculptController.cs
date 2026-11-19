using UnityEngine;
using UnityEngine.InputSystem;

// Temporary desktop controls for sculpting and rotating a billet.
// Uses the NEW Unity Input System package (no legacy Input calls).
public class MouseSculptController : MonoBehaviour
{
    [Header("Assign in Inspector")]
    public Camera sculptCamera;
    public DeformableMetal target;

    [Header("Sculpt Settings")]
    [Min(0.005f)] public float brushRadius = 0.13f;
    [Min(0.01f)] public float brushSpeed = 0.3f;  // Local units per second.
    [Min(0.1f)] public float smoothSpeed = 7f;   // Blend per second.

    [Header("Rotation")]
    [Min(0.01f)] public float rotationDegreesPerPixel = 0.35f;

    private MeshCollider targetCollider;
    private bool wasRotating;
    private Vector2 lastMousePosition;

    private void Start()
    {
        if (sculptCamera == null) sculptCamera = Camera.main;
        if (target == null || sculptCamera == null)
        {
            Debug.LogError("MouseSculptController: Assign a target billet and camera.", this);
            enabled = false;
            return;
        }

        targetCollider = target.GetComponent<MeshCollider>();
        if (targetCollider == null)
        {
            Debug.LogError("MouseSculptController: target requires a MeshCollider.", this);
            enabled = false;
        }
    }

    private void Update()
    {
        Mouse mouse = Mouse.current;
        Keyboard keyboard = Keyboard.current;
        if (mouse == null) return;

        Vector2 mousePosition = mouse.position.ReadValue();

        // On many mice the new Input System reports a scroll step as +/-120,
        // so normalize the sign to avoid maxing out the brush on one notch.
        float scrollY = mouse.scroll.ReadValue().y;
        if (Mathf.Abs(scrollY) > 0.001f)
            brushRadius = Mathf.Clamp(brushRadius + Mathf.Sign(scrollY) * 0.015f,
                                      0.025f, 0.4f);

        // Rotate the workpiece freely without moving it away from the camera.
        bool rightHeld = mouse.rightButton.isPressed;
        if (rightHeld)
        {
            if (wasRotating)
            {
                Vector2 delta = mousePosition - lastMousePosition;
                target.transform.Rotate(sculptCamera.transform.up,
                    -delta.x * rotationDegreesPerPixel, Space.World);
                target.transform.Rotate(sculptCamera.transform.right,
                    delta.y * rotationDegreesPerPixel, Space.World);
                Physics.SyncTransforms();
            }
            lastMousePosition = mousePosition;
            wasRotating = true;
        }
        else wasRotating = false;

        if (keyboard != null)
        {
            if (keyboard.fKey.wasPressedThisFrame)
                target.transform.Rotate(sculptCamera.transform.right, 180f, Space.World);
            if (keyboard.qKey.wasPressedThisFrame)
                target.transform.Rotate(sculptCamera.transform.forward, 90f, Space.World);
            if (keyboard.eKey.wasPressedThisFrame)
                target.transform.Rotate(sculptCamera.transform.forward, -90f, Space.World);
            if (keyboard.rKey.wasPressedThisFrame)
                target.transform.rotation = Quaternion.identity;
            if (keyboard.backspaceKey.wasPressedThisFrame)
                target.ResetShape();
        }

        // Right mouse rotates. Left mouse sculpts only when right isn't held.
        if (!mouse.leftButton.isPressed || rightHeld) return;

        Physics.SyncTransforms();
        Ray ray = sculptCamera.ScreenPointToRay(mousePosition);
        if (!targetCollider.Raycast(ray, out RaycastHit hit, 100f)) return;

        DeformableMetal.BrushMode mode = DeformableMetal.BrushMode.Push;
        if (keyboard != null && keyboard.shiftKey.isPressed)
            mode = DeformableMetal.BrushMode.Pull;
        else if (keyboard != null && keyboard.ctrlKey.isPressed)
            mode = DeformableMetal.BrushMode.Smooth;

        float amount = (mode == DeformableMetal.BrushMode.Smooth ? smoothSpeed : brushSpeed)
                       * Time.deltaTime;
        target.ApplyBrush(hit.point, hit.normal, brushRadius, amount, mode);
    }

    private void OnGUI()
    {
        if (!enabled || target == null) return;
        GUI.Box(new Rect(12, 12, 445, 99),
            "LEFT DRAG = push    SHIFT + LEFT DRAG = pull\n" +
            "CTRL + LEFT DRAG = smooth    WHEEL = brush radius\n" +
            "RIGHT DRAG = rotate    F = flip    Q/E = roll\n" +
            "R = reset rotation    BACKSPACE = reset mesh");
    }
}
