using UnityEngine;
using UnityEngine.UIElements;

public class RotateReticle : MonoBehaviour
{
    [SerializeField] public Transform t;
    public float rotationSpeed = 90f; // rotation speed
    void Update()
    {
        t.Rotate(0, rotationSpeed, 0, Space.World);
    }
}
