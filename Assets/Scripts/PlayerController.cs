using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(CharacterController))]
public class PlayerController : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField, Min(0f)] private float walkSpeed = 2.5f;
    [SerializeField, Min(0.01f)] private float acceleration = 10f;
    [SerializeField, Min(0.01f)] private float deceleration = 12f;
    [SerializeField, Min(0.01f)] private float gravity = 20f;
    [SerializeField, Min(0.01f)] private float groundStickSpeed = 4f;

    [Header("Mouse Look")]
    [SerializeField] private Transform cameraTransform;
    [SerializeField, Min(0f)] private float mouseSensitivity = 0.12f;
    [SerializeField, Range(0f, 89f)] private float maxLookAngle = 85f;

    private CharacterController controller;
    private Vector3 horizontalVelocity;
    private float verticalVelocity;
    private float pitch;
    public bool ControlsLocked { get; private set; }

    public void SetControlsLocked(bool locked)
    {
        ControlsLocked = locked;
        if (locked)
        {
            horizontalVelocity = Vector3.zero;
            verticalVelocity = 0f;
        }
    }

    private void Awake()
    {
        controller = GetComponent<CharacterController>();

        if (cameraTransform == null)
        {
            Debug.LogError("Assign the player camera to PlayerController.", this);
            enabled = false;
            return;
        }

        pitch = Mathf.DeltaAngle(0f, cameraTransform.localEulerAngles.x);
    }

    private void OnEnable()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    private void OnDisable()
    {
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        horizontalVelocity = Vector3.zero;
        verticalVelocity = 0f;
    }

    private void Update()
    {
        if (ControlsLocked)
            return;

        Look();
        Move();
    }

    private void Look()
    {
        if (Mouse.current == null || Cursor.lockState != CursorLockMode.Locked)
            return;

        Vector2 mouseDelta = Mouse.current.delta.ReadValue() * mouseSensitivity;

        transform.Rotate(Vector3.up, mouseDelta.x, Space.World);

        pitch = Mathf.Clamp(pitch - mouseDelta.y, -maxLookAngle, maxLookAngle);
        cameraTransform.localRotation = Quaternion.Euler(pitch, 0f, 0f);
    }

    private void Move()
    {
        Vector2 input = Vector2.zero;
        Keyboard keyboard = Keyboard.current;

        if (keyboard != null && Cursor.lockState == CursorLockMode.Locked)
        {
            if (keyboard.wKey.isPressed) input.y += 1f;
            if (keyboard.sKey.isPressed) input.y -= 1f;
            if (keyboard.dKey.isPressed) input.x += 1f;
            if (keyboard.aKey.isPressed) input.x -= 1f;
        }

        input = Vector2.ClampMagnitude(input, 1f);

        Vector3 direction = transform.right * input.x + transform.forward * input.y;
        Vector3 targetVelocity = direction * walkSpeed;
        float rate = input.sqrMagnitude > 0f ? acceleration : deceleration;

        horizontalVelocity = Vector3.MoveTowards(
            horizontalVelocity, targetVelocity, rate * Time.deltaTime);

        if (controller.isGrounded)
            verticalVelocity = -groundStickSpeed;
        else
            verticalVelocity -= gravity * Time.deltaTime;

        Vector3 velocity = horizontalVelocity + Vector3.up * verticalVelocity;
        CollisionFlags flags = controller.Move(velocity * Time.deltaTime);

        if ((flags & CollisionFlags.Below) != 0)
            verticalVelocity = -groundStickSpeed;
    }
}
