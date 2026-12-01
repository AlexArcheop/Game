using UnityEngine;
using UnityEngine.InputSystem;

public class ThirdPersonCamera : MonoBehaviour
{
    public Transform target;
    public float distance = 4f;
    public float height = 1.6f;
    public float sensitivity = 0.15f;

    float yaw, pitch = 15f;

    void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
    }

    public void SetYaw(float y) { yaw = y; }

    void LateUpdate()
    {
        Vector2 d = Mouse.current.delta.ReadValue() * sensitivity;
        yaw += d.x;
        pitch = Mathf.Clamp(pitch - d.y, -20f, 60f);

        Quaternion rot = Quaternion.Euler(pitch, yaw, 0);
        Vector3 pivot = target.position + Vector3.up * height;
        transform.position = pivot - rot * Vector3.forward * distance;
        transform.rotation = rot;
    }
}