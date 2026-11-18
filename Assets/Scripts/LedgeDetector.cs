// Written by Gatai

using UnityEngine;

public class LedgeDetector : MonoBehaviour
{
    [Header("Detection")]
    [SerializeField] public float chestHeight = 1.0f;
    [SerializeField] public float wallDistance = 0.6f;
    [SerializeField] public float reachHeight = 2.0f;
    [SerializeField] public float ledgeDepth = 0.6f;

    // Other scripts read these after LedgeFound() returns true
    [SerializeField] public RaycastHit wallHit;
    [SerializeField] public RaycastHit topHit;

    bool IsGrounded()
    {
        return Physics.Raycast(transform.position + Vector3.up * 0.5f, Vector3.down, 0.6f, ~0, QueryTriggerInteraction.Ignore);
    }

    bool WallAhead()
    {
        Vector3 chest = transform.position + Vector3.up * chestHeight;
        return Physics.Raycast(chest, transform.forward, out wallHit, wallDistance, ~0, QueryTriggerInteraction.Ignore)
               && Mathf.Abs(wallHit.normal.y) < 0.3f;
    }

    bool LedgeAbove()
    {
        Vector3 origin = transform.position + Vector3.up * reachHeight
                       + transform.forward * (wallHit.distance + 0.1f);
        return Physics.Raycast(origin, Vector3.down, out topHit, ledgeDepth, ~0, QueryTriggerInteraction.Ignore)
               && topHit.normal.y > 0.7f;
    }

    public bool LedgeFound()
    {
        return !IsGrounded() && WallAhead() && LedgeAbove();
    }
}
