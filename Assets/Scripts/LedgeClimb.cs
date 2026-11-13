using UnityEngine;
using UnityEngine.InputSystem;


[RequireComponent(typeof(Rigidbody), typeof(MovementScript), typeof(LedgeDetector))]

public class LedgeClimb : MonoBehaviour
{
    [Header("Hanging")]
    [SerializeField]public float hangOffset = 1.7f;
    [SerializeField]public float hangDistance = 0.4f;

    [Header("Climbing")]
    [SerializeField]public float climbSpeed = 3f;
    [SerializeField]public float climbForward = 0.6f;
    [SerializeField]public float regrabDelay = 0.5f;

    [SerializeField] private Rigidbody rb;
    [SerializeField] private MovementScript movement;
    [SerializeField] private LedgeDetector detector;

    [SerializeField] private Vector3 wallNormal;
    [SerializeField] private Vector3 topPoint;
    [SerializeField] private Vector3 climbTarget;

    [SerializeField] private bool isHanging;
    [SerializeField] private bool isClimbing;
    [SerializeField] private float nextGrabTime;

   
    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
        movement = GetComponent<MovementScript>();
        detector = GetComponent<LedgeDetector>();
    }

    // Update is called once per frame
    void Update()
    {
        if (isClimbing)
        {
            Climb();
        }

        else if (isHanging)
        {
            HangInput();
        }
            
        else if (CanGrab())
        {
            Grab();
        }
           

    }
    bool CanGrab()
    {
        return Time.time >= nextGrabTime && rb.linearVelocity.y < 1f && detector.LedgeFound();
    }

    void Grab()
    {
        isHanging = true;
        movement.enabled = false;
        rb.linearVelocity = Vector3.zero;
        rb.isKinematic = true;

        RaycastHit wallHit = detector.wallHit;
        RaycastHit topHit = detector.topHit;

        wallNormal = new Vector3(wallHit.normal.x, 0f, wallHit.normal.z).normalized;
        transform.position = new Vector3(wallHit.point.x, topHit.point.y - hangOffset, wallHit.point.z)
                           + wallNormal * hangDistance;
        transform.rotation = Quaternion.LookRotation(-wallNormal);
    }

    void HangInput()
    {
        Keyboard keyboard = Keyboard.current;

        if (keyboard.spaceKey.wasPressedThisFrame || keyboard.wKey.wasPressedThisFrame)
            StartClimb();
        else if (keyboard.sKey.wasPressedThisFrame || keyboard.cKey.wasPressedThisFrame)
            LetGo();
    }

    void StartClimb()
    {
        isClimbing = true;

        Vector3 upPoint = new Vector3(transform.position.x, detector.topHit.point.y + 0.05f, transform.position.z);
        topPoint = upPoint - wallNormal * (hangDistance + climbForward);
        climbTarget = upPoint;
    }

    void Climb()
    {
        transform.position = Vector3.MoveTowards(transform.position, climbTarget, climbSpeed * Time.deltaTime);

        if (transform.position != climbTarget) return;

        if (climbTarget == topPoint)
            LetGo();
        else
            climbTarget = topPoint;
    }

    void LetGo()
    {
        isHanging = false;
        isClimbing = false;
        nextGrabTime = Time.time + regrabDelay;

        rb.isKinematic = false;
        movement.enabled = true;
    }
}
