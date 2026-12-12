// Written by Jordan Ng

using UnityEngine;
using UnityEngine.AI;

// Sends the guard's movement speed and combat events to its Animator.
// The blend tree uses Speed to choose between idle, walk and run.

public class EnemyAnimation : MonoBehaviour
{
    public Animator animator;
    NavMeshAgent agent;

    void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
    }

    void Update()
    {
        // The agent is switched off when the guard dies, so stop updating then
        if (animator == null || agent == null || !agent.enabled) return;

        // The agent's real speed (not its target speed) keeps the animation matched
        // to how fast the guard is actually moving, including slowing down at corners
        animator.SetFloat("Speed", agent.velocity.magnitude, 0.1f, Time.deltaTime);
    }

    // Called by SecurityGuard when it hits the player
    public void PlayAttack()
    {
        if (animator != null) animator.SetTrigger("Attack");
    }

    // Called by SecurityGuard when the player hits it
    public void PlayHit()
    {
        if (animator != null) animator.SetTrigger("Hit");
    }
}