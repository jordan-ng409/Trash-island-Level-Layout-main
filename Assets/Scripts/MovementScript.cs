// Written by Gatai

using UnityEngine;
using UnityEngine.InputSystem;


// Moves the player with a Rigidbody. Movement is relative to the camera: the player turns to
// face where the camera looks, then walks, sprints, crouches or jumps from there.

[RequireComponent(typeof(Rigidbody), typeof(CapsuleCollider))]
public class MovementScript : MonoBehaviour
{
    [Header("Movement")]
    public float horizontalInput;   // -1 to 1, also read by PlayerAnimation
    public float verticalInput;     // -1 to 1, also read by PlayerAnimation
    public float moveSpeed = 5f;
    public float sprintSpeed = 9f;
    public float crouchSpeed = 2.5f;
    public float turnSpeed = 10f;

    [Header("Crouching")]
    public float standingHeight = 1.5f;
    public float crouchHeight = 1.0f;

    [Header("Jump and Fall")]
    public float jumpForce = 5f;
    public float gravityMultiplier = 10f;   // makes falling feel heavier than real gravity
    public float jumpCooldown = 0.5f;

    private CapsuleCollider capsuleCollider;
    private Rigidbody rb;
    private Transform cam;
    private float nextJumpTime;   // the earliest time the next jump is allowed

    private void Awake()
    {
        capsuleCollider = GetComponent<CapsuleCollider>();
        rb = GetComponent<Rigidbody>();

        // Physics must not tip the player over, because rotation is handled by Look() instead
        rb.freezeRotation = true;

        cam = Camera.main.transform;

        // Lock the mouse to the game window for camera control
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    // Input and visuals run every frame; physics runs in FixedUpdate so movement stays consistent
    private void Update()
    {
        Look();
        Jump();
        Crouch();
    }

    private void FixedUpdate()
    {
        Move();
        ApplyExtraGravity();
    }

    // Turns the player to face the same direction as the camera (left and right only).
    // Quaternion.Slerp rotates smoothly toward the target instead of snapping to it.
    private void Look()
    {
        Quaternion targetRotation = Quaternion.Euler(0f, cam.eulerAngles.y, 0f);
        transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, turnSpeed * Time.deltaTime);
    }

    // Reads W, A, S and D. It also stores the raw values, because PlayerAnimation needs them.
    private Vector3 ReadMovementInput()
    {
        Keyboard keyboard = Keyboard.current;

        horizontalInput = 0f;
        verticalInput = 0f;

        if (keyboard.wKey.isPressed) verticalInput += 1f;
        if (keyboard.sKey.isPressed) verticalInput -= 1f;
        if (keyboard.dKey.isPressed) horizontalInput += 1f;
        if (keyboard.aKey.isPressed) horizontalInput -= 1f;

        // Normalizing keeps diagonal movement from being faster than straight movement
        return new Vector3(horizontalInput, 0f, verticalInput).normalized;
    }

    private void Move()
    {
        float currentSpeed = moveSpeed;
        if (IsCrouching())
            currentSpeed = crouchSpeed;
        else if (IsSprinting())
            currentSpeed = sprintSpeed;

        Vector3 input = ReadMovementInput();

        // The player always faces the camera direction, so "forward" and "right" are relative to it
        Vector3 moveDirection = transform.forward * input.z + transform.right * input.x;
        Vector3 velocity = moveDirection * currentSpeed;

        // Keep the current vertical speed so gravity and jumps aren't overwritten
        velocity.y = rb.linearVelocity.y;
        rb.linearVelocity = velocity;
    }

    private void Jump()
    {
        if (Keyboard.current.spaceKey.wasPressedThisFrame && CanJump())
        {
            // An impulse is a single instant push, which is what a jump needs
            rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
            nextJumpTime = Time.time + jumpCooldown;
        }
    }

    private bool CanJump()
    {
        return IsGrounded() && Time.time >= nextJumpTime;
    }

    // Adds extra downward acceleration while in the air so jumps feel snappy instead of floaty.
    // The multiplier is reduced by 1 because normal gravity is already being applied.
    private void ApplyExtraGravity()
    {
        if (IsGrounded()) return;

        rb.AddForce(Physics.gravity * (gravityMultiplier - 1f), ForceMode.Acceleration);
    }

    // Shrinks the collider while crouching so the player can fit in lower spaces
    private void Crouch()
    {
        float targetHeight = IsCrouching() ? crouchHeight : standingHeight;

        capsuleCollider.height = targetHeight;
        // The player's pivot is at its feet, so the center must sit at half the height to keep the feet on the ground
        capsuleCollider.center = new Vector3(0f, targetHeight / 2f, 0f);
    }

    // Public because PlayerAnimation uses the same checks, so the logic lives in one place.

    // A short ray straight down. It starts 0.3 units above the feet so it doesn't begin inside
    // the terrain, and is only 0.5 units long. Triggers are ignored so pickups don't count as ground.
    public bool IsGrounded()
    {
        return Physics.Raycast(transform.position + Vector3.up * 0.3f, Vector3.down, 0.5f, ~0, QueryTriggerInteraction.Ignore);
    }

    // Sprinting only works while moving forward and not crouching
    public bool IsSprinting()
    {
        return Keyboard.current.leftShiftKey.isPressed && verticalInput > 0f && !IsCrouching();
    }

    public bool IsCrouching()
    {
        return Keyboard.current.cKey.isPressed;
    }
}