// Written by Gatai

using UnityEngine;
using UnityEngine.InputSystem;

// Sends the player's movement and actions to the Animator, so the blend tree
// plays the right clip (idle, walk, run, strafe, crouch, jump, punch, hit, pickup).

public class PlayerAnimation : MonoBehaviour
{
    public Animator animator;

    MovementScript movement;
    Rigidbody rb;
    bool wasGrounded = true;   // last frame's ground state, used to detect the moment of jumping

    void Awake()
    {
        movement = GetComponent<MovementScript>();
        rb = GetComponent<Rigidbody>();
    }

    void Update()
    {
        if (animator == null || Keyboard.current == null) return;

        bool crouching = movement.IsCrouching();
        bool sprinting = movement.IsSprinting();
        bool grounded = movement.IsGrounded();

        // The blend tree has walk at 1 and run at 2 on the forward axis,
        // so doubling the forward value while sprinting makes it play the run clip
        float forward = movement.verticalInput * (sprinting ? 2f : 1f);

        // The last two numbers smooth the change over 0.1 seconds,
        // so the character blends between clips instead of snapping
        animator.SetFloat("MoveX", movement.horizontalInput, 0.1f, Time.deltaTime);
        animator.SetFloat("MoveY", forward, 0.1f, Time.deltaTime);
        animator.SetBool("Crouch", crouching);
        animator.SetBool("Grounded", grounded);

        // The timeScale check stops clicks in the pause menu from triggering a punch
        if (Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame && Time.timeScale > 0f)
        {
            animator.SetTrigger("Punch");
        }

        // A jump is the moment the player leaves the ground while moving upward.
        // Checking the upward speed avoids triggering it when simply walking off a ledge.
        if (wasGrounded && !grounded && rb.linearVelocity.y > 0.5f)
        {
            animator.SetTrigger("Jump");
        }

        wasGrounded = grounded;
    }

    // Called by Player when it takes damage
    public void PlayHit()
    {
        if (animator != null) animator.SetTrigger("Hit");
    }

    // Called by PartPickup when the player collects a part
    public void PlayPickup()
    {
        if (animator != null) animator.SetTrigger("Pickup");
    }
}