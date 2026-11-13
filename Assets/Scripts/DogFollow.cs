// Written by Jordan Ng

using UnityEngine;

public class DogFollow : MonoBehaviour
{
    public float speed = 4f;             // keep this a bit below the player's sprint speed
    public float followDistance = 2.5f;  // the dog stops this far from the player
    public float turnSpeed = 8f;
    public float groundOffset = 0.1f;    // raise this if the dog sinks into the ground

    Transform player;
    bool following = false;

    // DogPickup calls this when the player touches the dog
    public void StartFollowing(Transform target)
    {
        player = target;
        following = true;
    }

    void Update()
    {
        if (!following || player == null) return;

        // Direction to the player, kept flat on the ground
        Vector3 toPlayer = player.position - transform.position;
        toPlayer.y = 0f;

        if (toPlayer.magnitude > followDistance)
        {
            Vector3 direction = toPlayer.normalized;
            transform.position += direction * speed * Time.deltaTime;
            transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(direction), turnSpeed * Time.deltaTime);
        }

        // Keep the dog standing on the ground
        RaycastHit hit;
        Vector3 origin = transform.position + Vector3.up * 2f;
        if (Physics.Raycast(origin, Vector3.down, out hit, 10f, ~0, QueryTriggerInteraction.Ignore))
        {
            Vector3 pos = transform.position;
            pos.y = hit.point.y + groundOffset;
            transform.position = pos;
        }
    }
}