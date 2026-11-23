using UnityEngine;
using UnityEngine.AI;

namespace TrashIsland
{
    public class SecurityGuard : Character, IDamageable
    {
        public Transform PlayerTarget;

        private float chaseRange = 8f;
        private float speed = 3f;
        private bool isChasing = false;

        private NavMeshAgent agent;
        private Vector3 startPosition;
        private float damageCooldown = 1f;
        private float nextDamageTime = 0f;

        protected override void Start()
        {
            base.Start();

            agent = GetComponent<NavMeshAgent>();
            agent.speed = speed;
            startPosition = transform.position;

            if (PlayerTarget == null)
            {
                GameObject player = GameObject.FindGameObjectWithTag("Player");
                if (player != null) PlayerTarget = player.transform;
            }

            SetNewPatrolTarget();
        }

        private void Update()
        {
            if (PlayerTarget == null || !agent.enabled) return;

            float distance = Vector3.Distance(transform.position, PlayerTarget.position);

            if (distance <= chaseRange)
            {
                isChasing = true;
            }
            else if (distance > chaseRange + 3f)
            {
                isChasing = false;
            }

            if (isChasing)
            {
                agent.SetDestination(PlayerTarget.position);
            }
            else
            {
                Patrol();
            }
        }

        private void Patrol()
        {
            if (!agent.pathPending && agent.remainingDistance < 1f)
            {
                SetNewPatrolTarget();
            }
        }

        private void SetNewPatrolTarget()
        {
            // A random spot within 15 units of where this guard started
            Vector3 randomPoint = startPosition + new Vector3(Random.Range(-15f, 15f), 0f, Random.Range(-15f, 15f));

            NavMeshHit hit;
            if (NavMesh.SamplePosition(randomPoint, out hit, 5f, NavMesh.AllAreas))
            {
                agent.SetDestination(hit.position);
            }
        }

        private void OnCollisionStay(Collision collision)
        {
            if (!collision.gameObject.CompareTag("Player")) return;
            if (Time.time < nextDamageTime) return;

            Player playerObject = collision.gameObject.GetComponent<Player>();

            if (playerObject != null)
            {
                nextDamageTime = Time.time + damageCooldown;
                playerObject.TakeDamage(10);
                Debug.Log("Guard caught you!");
            }
        }

        public void TakeDamage(int damage)
        {
            FlashRed();
            Health -= damage;
            Debug.Log("Guard Health: " + Health);

            if (Health <= 0)
            {
                Die();
            }
        }

        public override void Die()
        {
            agent.enabled = false;
            transform.rotation = Quaternion.Euler(0, 0, 90);
            Destroy(gameObject, 2f);
        }
    }
}