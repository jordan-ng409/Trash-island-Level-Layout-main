// Written by Jordan Ng

using UnityEngine;

public class DogFollow : MonoBehaviour
{
    public float speed = 4f;             // keep this a bit below the player's sprint speed
    public float followDistance = 2.5f;  // the dog stops this far from the player
    public float turnSpeed = 8f;
    public float groundOffset = 0.1f;    // raise this if the dog sinks into the ground

    public Animator animator;                      // the dog model's Animator
    public string speedParameter = "Speed";        // Float parameter name, or leave empty
    public string walkBoolParameter = "";          // Bool parameter name, or leave empty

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

        bool moving = false;

        Vector3 toPlayer = player.position - transform.position;
        toPlayer.y = 0f;

        if (toPlayer.magnitude > followDistance)
        {
            moving = true;
            Vector3 direction = toPlayer.normalized;
            transform.position += direction * speed * Time.deltaTime;
            transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(direction), turnSpeed * Time.deltaTime);
        }

        // Tell the Animator what the dog is doing
        if (animator != null)
        {
            if (speedParameter != "")
                animator.SetFloat(speedParameter, moving ? speed : 0f);

            if (walkBoolParameter != "")
                animator.SetBool(walkBoolParameter, moving);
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