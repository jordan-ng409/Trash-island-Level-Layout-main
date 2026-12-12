// Written by Jordan Ng

using UnityEngine;

public class DogFollow : MonoBehaviour
{
    public float walkSpeed = 4f;         // speed when the dog is close to the player
    public float runSpeed = 8f;          // speed when the dog is far behind
    public float runDistance = 6f;       // start running when this far from the player
    public float stopRunDistance = 4f;   // go back to walking when this close
    public float followDistance = 2.5f;  // the dog stops this far from the player
    public float turnSpeed = 8f;
    public float groundOffset = 0.1f;    // raise this if the dog sinks into the ground

    public Animator animator;                      // the dog model's Animator
    public string speedParameter = "Speed";        // Float parameter name, or leave empty
    public string walkBoolParameter = "";          // Bool parameter name, or leave empty

    Transform player;
    bool following = false;
    bool running = false;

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
        float currentSpeed = 0f;

        Vector3 toPlayer = player.position - transform.position;
        toPlayer.y = 0f;
        float distance = toPlayer.magnitude;

        if (distance > followDistance)
        {
            moving = true;

            // Run when far away, walk when close (two distances stop it flickering)
            if (distance > runDistance)
                running = true;
            else if (distance < stopRunDistance)
                running = false;

            currentSpeed = running ? runSpeed : walkSpeed;

            Vector3 direction = toPlayer.normalized;
            transform.position += direction * currentSpeed * Time.deltaTime;
            transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(direction), turnSpeed * Time.deltaTime);
        }
        else
        {
            running = false;
        }

        // Tell the Animator what the dog is doing
        if (animator != null)
        {
            if (speedParameter != "")
                animator.SetFloat(speedParameter, currentSpeed, 0.1f, Time.deltaTime);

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