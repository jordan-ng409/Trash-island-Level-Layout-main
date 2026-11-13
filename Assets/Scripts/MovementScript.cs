using UnityEditor.ShaderGraph.Internal;
using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody),typeof(CapsuleCollider))]
public class MovementScript : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField]public float horizontalInput;
    [SerializeField] public float verticalInput;
    [SerializeField] public float moveSpeed = 5f;
    [SerializeField] public float sprintSpeed = 9f;
    [SerializeField] public float crouchSpeed = 2.5f;

 
    [SerializeField] public float standingHeight = 1.5f;
    [SerializeField] public float crouchHeight = 1.0f;

    [SerializeField] private CapsuleCollider capsuleCollider;
    [SerializeField] public float turnSpeed = 10f;
    
    [Header("Jump and Fall")]
    [SerializeField] public float jumpForce = 5f;
    [SerializeField] public float gravityMultiplier = 10f;
    [SerializeField] public float jumpCooldown = 0.5f;
    [SerializeField] public float nextJumpTime;
    [Header("Camera Position")]
    [SerializeField] public Transform cam;

    [SerializeField] private Rigidbody rb;



    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void Awake()
    {
        capsuleCollider = GetComponent<CapsuleCollider>();
        rb = GetComponent<Rigidbody>();
        rb.freezeRotation = true;
        cam = Camera.main.transform;
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    // Update is called once per frame
    void Update()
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

    void Look()
    {
        Quaternion targetRotation = Quaternion.Euler(0f, cam.eulerAngles.y, 0f);
        transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, turnSpeed * Time.deltaTime);
    }
    Vector3 GetMovementInput()
    {
        Keyboard keyboard = Keyboard.current;

        horizontalInput = 0f;
        verticalInput = 0f;


        if (keyboard.wKey.isPressed) verticalInput += 1f;
        if (keyboard.sKey.isPressed) verticalInput -= 1f;
        if (keyboard.dKey.isPressed) horizontalInput += 1f;
        if (keyboard.aKey.isPressed) horizontalInput -= 1f;
        return new Vector3(horizontalInput, 0f, verticalInput).normalized;


    }
    void Jump()
    {
        if (Keyboard.current.spaceKey.wasPressedThisFrame && CanJump())
        {
            rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
            nextJumpTime = Time.time + jumpCooldown;
        }



    }
    bool CanJump()
    {
        return IsGrounded() && Time.time >= nextJumpTime;
    }


    bool IsGrounded()
    {
        return Physics.Raycast(transform.position + Vector3.up * 0.3f, Vector3.down * 0.6f);
    }

    void Move()
    {
        float currentSpeed = moveSpeed;
        if (isCrouching())
            currentSpeed = crouchSpeed;
        else if(IsSprinting())
            currentSpeed = sprintSpeed;
        Vector3 Input = GetMovementInput();
        Vector3 moveDir = transform.forward * Input.z + transform.right * Input.x;
        Vector3 velocity = moveDir * currentSpeed;
        velocity.y = rb.linearVelocity.y;
        rb.linearVelocity = velocity;
    }

    void ApplyExtraGravity()
    {
        if (IsGrounded()) return;

        rb.AddForce(Physics.gravity * (gravityMultiplier - 1f), ForceMode.Acceleration);
    }
    bool IsSprinting()
    {
        return Keyboard.current.leftShiftKey.isPressed && verticalInput > 0f && !isCrouching();
    }
    bool isCrouching()
    {
        return Keyboard.current.cKey.isPressed;
    } 
   
    
    void Crouch()
    {
        float targetHeight = standingHeight;
        if (isCrouching())
        {
            targetHeight = crouchHeight;
        }
           
        
        capsuleCollider.height = targetHeight;
        capsuleCollider.center = new Vector3(0f, targetHeight / 2f, 0f);
    }

    
}