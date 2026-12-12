// Written by Gatai

using UnityEngine;
using UnityEngine.InputSystem;


// Lets the player grab a ledge, hang from it, and climb up. The player grabs automatically
// when LedgeDetector finds a ledge, then Space or W climbs and S or C lets go.

[RequireComponent(typeof(Rigidbody), typeof(MovementScript), typeof(LedgeDetector))]
public class LedgeClimb : MonoBehaviour
{
    [Header("Hanging")]
    public float hangOffset = 1.7f;      // how far below the ledge's top surface the player hangs
    public float hangDistance = 0.4f;    // how far the player hangs out from the wall

    [Header("Climbing")]
    public float climbSpeed = 3f;
    public float climbForward = 0.6f;    // how far onto the ledge the player ends up
    public float regrabDelay = 0.5f;     // pause after letting go, so the player doesn't instantly re-grab

    private Rigidbody rb;
    private MovementScript movement;
    private LedgeDetector detector;

    private Vector3 wallNormal;     // the direction the wall faces, pointing away from it
    private Vector3 standPoint;     // the spot on top of the ledge the player ends up at
    private Vector3 climbTarget;    // the point the player is currently moving toward

    private bool isHanging;
    private bool isClimbing;
    private float nextGrabTime;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
        movement = GetComponent<MovementScript>();
        detector = GetComponent<LedgeDetector>();
    }

    // The script is a small state machine: climbing, hanging, or free (looking for a ledge to grab)
    private void Update()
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

    // Only grab when not shooting upward, so a jump flies past a ledge and grabs on the way down
    private bool CanGrab()
    {
        return Time.time >= nextGrabTime && rb.linearVelocity.y < 1f && detector.LedgeFound();
    }

    private void Grab()
    {
        isHanging = true;

        // Hand control to this script: stop normal movement, freeze the body in place,
        // and make the Rigidbody kinematic so physics no longer moves it
        movement.enabled = false;
        rb.linearVelocity = Vector3.zero;
        rb.isKinematic = true;

        RaycastHit wallHit = detector.wallHit;
        RaycastHit topHit = detector.topHit;

        // Flatten the wall's normal to horizontal so the player stays upright
        wallNormal = new Vector3(wallHit.normal.x, 0f, wallHit.normal.z).normalized;

        // Hang at the wall point, lowered below the ledge's top surface, then pushed out from the wall
        transform.position = new Vector3(wallHit.point.x, topHit.point.y - hangOffset, wallHit.point.z)
                           + wallNormal * hangDistance;

        // Face into the wall (the opposite of the wall's normal)
        transform.rotation = Quaternion.LookRotation(-wallNormal);
    }

    private void HangInput()
    {
        Keyboard keyboard = Keyboard.current;

        if (keyboard.spaceKey.wasPressedThisFrame || keyboard.wKey.wasPressedThisFrame)
            StartClimb();
        else if (keyboard.sKey.wasPressedThisFrame || keyboard.cKey.wasPressedThisFrame)
            LetGo();
    }

    // The climb has two steps: straight up to just above the ledge, then forward onto it
    private void StartClimb()
    {
        isClimbing = true;

        Vector3 abovePoint = new Vector3(transform.position.x, detector.topHit.point.y + 0.05f, transform.position.z);

        // Moving against the wall's normal pushes the player into the wall's side, onto the ledge
        standPoint = abovePoint - wallNormal * (hangDistance + climbForward);
        climbTarget = abovePoint;   // step one
    }

    private void Climb()
    {
        transform.position = Vector3.MoveTowards(transform.position, climbTarget, climbSpeed * Time.deltaTime);

        // MoveTowards lands exactly on the target, so the comparison is safe here
        if (transform.position != climbTarget) return;

        if (climbTarget == standPoint)
            LetGo();                    // step two finished, the player is on the ledge
        else
            climbTarget = standPoint;   // step one finished, now move forward
    }

    // Returns control to normal movement and physics
    private void LetGo()
    {
        isHanging = false;
        isClimbing = false;
        nextGrabTime = Time.time + regrabDelay;

        rb.isKinematic = false;
        movement.enabled = true;
    }
}