using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerAnimation : MonoBehaviour
{
    public Animator animator;

    MovementScript movement;
    Rigidbody rb;
    bool wasGrounded = true;

    void Awake()
    {
        movement = GetComponent<MovementScript>();
        rb = GetComponent<Rigidbody>();
    }

    void Update()
    {
        if (animator == null || Keyboard.current == null) return;

        bool crouching = Keyboard.current.cKey.isPressed;
        bool sprinting = Keyboard.current.leftShiftKey.isPressed && movement.verticalInput > 0f && !crouching;

        // Sprinting doubles the forward value so the blend tree plays the run clip
        float forward = movement.verticalInput * (sprinting ? 2f : 1f);

        animator.SetFloat("MoveX", movement.horizontalInput, 0.1f, Time.deltaTime);
        animator.SetFloat("MoveY", forward, 0.1f, Time.deltaTime);
        animator.SetBool("Crouch", crouching);

        bool grounded = Physics.Raycast(transform.position + Vector3.up * 0.3f, Vector3.down, 0.5f, ~0, QueryTriggerInteraction.Ignore);
        animator.SetBool("Grounded", grounded);

        if (Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame && Time.timeScale > 0f)
        {
            animator.SetTrigger("Punch");
        }

        if (wasGrounded && !grounded && rb.linearVelocity.y > 0.5f)
            animator.SetTrigger("Jump");

        wasGrounded = grounded;
    }

    public void PlayHit()
    {
        if (animator != null) animator.SetTrigger("Hit");
    }

    public void PlayPickup()
    {
        if (animator != null) animator.SetTrigger("Pickup");
    }
}