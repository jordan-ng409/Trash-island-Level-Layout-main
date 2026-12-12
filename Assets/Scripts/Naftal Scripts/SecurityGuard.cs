// Written by Naftal

using UnityEngine;
using UnityEngine.AI;

namespace TrashIsland
{
   
    // An enemy guard. It patrols random spots near where it started, chases the player when they
    // come close, and damages them on contact. Movement uses a NavMeshAgent, so the guard
    // walks around obstacles instead of through them.
    
    public class SecurityGuard : Character, IDamageable
    {
        public Transform PlayerTarget;

        private float chaseRange = 8f;         // the guard starts chasing inside this distance
        private float loseRangeBuffer = 3f;    // extra distance beyond chaseRange before it gives up
        private float patrolSpeed = 2f;        // basically, the walking speed
        private float chaseSpeed = 6f;         // the running speed
        private float patrolRadius = 15f;      // how far from its start position it wanders
        private int contactDamage = 5;
        private float damageCooldown = 1f;     // seconds between hits
        private float nextDamageTime = 0f;

        private bool isChasing = false;
        private NavMeshAgent agent;
        private Vector3 startPosition;
        private EnemyAnimation enemyAnimation;

        protected override void Start()
        {
            base.Start();

            agent = GetComponent<NavMeshAgent>();
            enemyAnimation = GetComponent<EnemyAnimation>();
            agent.speed = patrolSpeed;
            startPosition = transform.position;

            // Find the player automatically if it wasn't assigned in the Inspector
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

            // Starting a chase and ending one use different distances (hysteresis).
            // With a single distance, a player standing right at the edge would make
            // the guard flip between chasing and patrolling every frame.
            if (distance <= chaseRange)
            {
                isChasing = true;
            }
            else if (distance > chaseRange + loseRangeBuffer)
            {
                isChasing = false;
            }

            agent.speed = isChasing ? chaseSpeed : patrolSpeed;

            if (isChasing)
            {
                // Updated every frame because the player keeps moving
                agent.SetDestination(PlayerTarget.position);
            }
            else
            {
                Patrol();
            }
        }

        private void Patrol()
        {
            // pathPending is true while the agent is still calculating a route,
            // and remainingDistance isn't reliable until that finishes
            if (!agent.pathPending && agent.remainingDistance < 1f)
            {
                SetNewPatrolTarget();
            }
        }

        // Picks a random spot near the guard's starting position and sends the agent there
        private void SetNewPatrolTarget()
        {
            Vector3 randomPoint = startPosition + new Vector3(Random.Range(-patrolRadius, patrolRadius), 0f, Random.Range(-patrolRadius, patrolRadius));

            // The random point may be inside a wall or off the map, so snap it to the nearest
            // walkable NavMesh position (within 5 units). If there isn't one, keep the old target.
            NavMeshHit hit;
            if (NavMesh.SamplePosition(randomPoint, out hit, 5f, NavMesh.AllAreas))
            {
                agent.SetDestination(hit.position);
            }
        }

        // OnCollisionStay runs every physics frame while touching the player,
        // so the cooldown stops it from dealing damage on every single frame
        private void OnCollisionStay(Collision collision)
        {
            if (!collision.gameObject.CompareTag("Player")) return;
            if (Time.time < nextDamageTime) return;

            Player playerObject = collision.gameObject.GetComponent<Player>();

            if (playerObject != null)
            {
                nextDamageTime = Time.time + damageCooldown;
                playerObject.TakeDamage(contactDamage);
                if (enemyAnimation != null) enemyAnimation.PlayAttack();
            }
        }

        public void TakeDamage(int damage)
        {
            FlashRed();
            Health -= damage;

            // Only flinch if it survived, so the hit animation doesn't fight the death
            if (Health > 0 && enemyAnimation != null) enemyAnimation.PlayHit();

            if (Health <= 0)
            {
                Die();
            }
        }

        public override void Die()
        {
            agent.enabled = false;                           // stop moving
            transform.rotation = Quaternion.Euler(0, 0, 90); // tip over as a simple death effect
            Destroy(gameObject, 2f);                         // leave the body there for 2 seconds
        }
    }
}