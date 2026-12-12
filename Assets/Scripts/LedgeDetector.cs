// Written by Gatai

using UnityEngine;

// Detects a ledge the player can climb. It uses three raycasts: a wall in front at chest height,
// a flat surface on top of that wall, and no ground under the player (so it only works in the air).
// Currently, the only "ledge" in the current level are the terrain that blocks the plane. 

public class LedgeDetector : MonoBehaviour
{
    [Header("Detection")]
    public float chestHeight = 1.0f;    // height of the ray that looks for a wall
    public float wallDistance = 0.6f;   // how far ahead the wall can be
    public float reachHeight = 2.0f;    // height above the feet where the top-of-ledge ray starts
    public float ledgeDepth = 0.6f;     // how far down that ray looks for the ledge's surface

    // Other scripts read these after LedgeFound() returns true
    public RaycastHit wallHit;
    public RaycastHit topHit;

    // True if the player is standing on something. Ledges only count while airborne.
    bool IsGrounded()
    {
        return Physics.Raycast(transform.position + Vector3.up * 0.5f, Vector3.down, 0.6f, ~0, QueryTriggerInteraction.Ignore);
    }

    // Looks straight ahead at chest height. The normal check (a wall's normal points sideways,
    // so its Y value is near 0) rejects slopes and floors.
    bool WallAhead()
    {
        Vector3 chest = transform.position + Vector3.up * chestHeight;
        return Physics.Raycast(chest, transform.forward, out wallHit, wallDistance, ~0, QueryTriggerInteraction.Ignore)
               && Mathf.Abs(wallHit.normal.y) < 0.3f;
    }

    // Starts above the wall, just past the point where the wall was hit, and looks straight down.
    // A surface normal with Y above 0.7 means the surface is nearly flat, so it can be stood on.
    bool LedgeAbove()
    {
        Vector3 origin = transform.position + Vector3.up * reachHeight
                       + transform.forward * (wallHit.distance + 0.1f);
        return Physics.Raycast(origin, Vector3.down, out topHit, ledgeDepth, ~0, QueryTriggerInteraction.Ignore)
               && topHit.normal.y > 0.7f;
    }

    // The checks run in this order because LedgeAbove() depends on the wall hit from WallAhead()
    public bool LedgeFound()
    {
        return !IsGrounded() && WallAhead() && LedgeAbove();
    }
}