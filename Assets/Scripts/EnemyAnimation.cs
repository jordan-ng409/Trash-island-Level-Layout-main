using UnityEngine;
using UnityEngine.AI;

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
        if (animator == null || agent == null || !agent.enabled) return;
        animator.SetFloat("Speed", agent.velocity.magnitude, 0.1f, Time.deltaTime);
    }

    public void PlayAttack()
    {
        if (animator != null) animator.SetTrigger("Attack");
    }

    public void PlayHit()
    {
        if (animator != null) animator.SetTrigger("Hit");
    }
}