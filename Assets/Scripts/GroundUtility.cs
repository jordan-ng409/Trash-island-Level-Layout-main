// Written by Jordan Ng

using UnityEngine;

// This code is a shared helper for placing objects on the terrain surface.

public static class GroundUtility
{
    // Casts a ray straight down from above the given position and returns that position
    // moved onto whatever the ray hits, plus a height offset. If nothing is hit,
    // the original position is returned unchanged.
    public static Vector3 SnapToGround(Vector3 position, float heightOffset, float castHeight = 50f, float castDistance = 200f)
    {
        Vector3 origin = position + Vector3.up * castHeight;

        if (Physics.Raycast(origin, Vector3.down, out RaycastHit hit, castDistance, ~0, QueryTriggerInteraction.Ignore))
        {
            return new Vector3(position.x, hit.point.y + heightOffset, position.z);
        }

        return position;
    }
}