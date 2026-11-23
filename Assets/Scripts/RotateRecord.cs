using UnityEngine;

public class RotateRecord : MonoBehaviour
{
    [SerializeField] float rotateSpeed = 3.0f;

    void Update()
    {
        transform.Rotate(0, rotateSpeed, 0);
    }
}
