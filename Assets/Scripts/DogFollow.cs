// Written by Jordan Ng

using UnityEngine;

// Makes the dog follow the player once it has been found. The dog walks when it is close
// and runs to catch up when the player gets ahead, and it reports its speed to the Animator.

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

            // Two different distances for starting and stopping a run stop the dog flickering between gaits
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

        UpdateAnimator(currentSpeed, moving);

        // The dog moves in a flat line, so its height is re-set to the terrain every frame
        transform.position = GroundUtility.SnapToGround(transform.position, groundOffset, 2f, 10f);
    }

    void UpdateAnimator(float currentSpeed, bool moving)
    {
        if (animator == null) return;

        if (!string.IsNullOrEmpty(speedParameter))
            animator.SetFloat(speedParameter, currentSpeed, 0.1f, Time.deltaTime);

        if (!string.IsNullOrEmpty(walkBoolParameter))
            animator.SetBool(walkBoolParameter, moving);
    }
}