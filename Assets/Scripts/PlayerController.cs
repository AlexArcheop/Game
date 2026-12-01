using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(CharacterController))]
public class PlayerController : MonoBehaviour
{
    public float speed = 5f;
    public float rotationSpeed = 12f;
    public float gravity = -20f;
    public Transform cam;

    CharacterController controller;
    Animator animator;
    float verticalVelocity;

    void Start()
    {
        controller = GetComponent<CharacterController>();
        animator = GetComponent<Animator>();
        if (cam == null) cam = Camera.main.transform;
    }

    void Update()
    {
        var kb = Keyboard.current;
        float x = (kb.dKey.isPressed ? 1 : 0) - (kb.aKey.isPressed ? 1 : 0);
        float z = (kb.wKey.isPressed ? 1 : 0) - (kb.sKey.isPressed ? 1 : 0);
        Vector3 input = new Vector3(x, 0, z).normalized;

        Vector3 camFwd = cam.forward; camFwd.y = 0; camFwd.Normalize();
        Vector3 camRight = cam.right; camRight.y = 0; camRight.Normalize();
        Vector3 dir = camFwd * input.z + camRight * input.x;

        if (dir.sqrMagnitude > 0.01f)
        {
            Quaternion target = Quaternion.LookRotation(dir);
            transform.rotation = Quaternion.Slerp(transform.rotation, target, rotationSpeed * Time.deltaTime);
        }

        if (controller.isGrounded && verticalVelocity < 0) verticalVelocity = -2f;
        verticalVelocity += gravity * Time.deltaTime;

        controller.Move((dir * speed + Vector3.up * verticalVelocity) * Time.deltaTime);
        animator.SetFloat("Speed", dir.magnitude, 0.1f, Time.deltaTime);
    }
}