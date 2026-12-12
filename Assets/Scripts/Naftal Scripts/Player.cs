using UnityEngine;

namespace TrashIsland
{
    public class Player : Character, IDamageable
    {
        private float attackRange = 3f;
        private int attackDamage = 25;
        private float attackCooldown = 0.5f;
        private float nextAttackTime = 0f;

        private bool isDead = false;

        private void Update()
        {
            if (isDead) return;

            if (Input.GetMouseButtonDown(0) && Time.time >= nextAttackTime)
            {
                nextAttackTime = Time.time + attackCooldown;
                Attack();
            }
        }

        private void Attack()
        {
            Collider[] hitObjects = Physics.OverlapSphere(transform.position, attackRange);

            foreach (Collider hit in hitObjects)
            {
                // Skip the player itself
                if (hit.GetComponentInParent<Player>() != null) continue;

                IDamageable target = hit.GetComponentInParent<IDamageable>();

                if (target != null)
                {
                    target.TakeDamage(attackDamage);
                }
            }
        }

        public void TakeDamage(int damage)
        {
            if (isDead) return;

            FlashRed();
            Health -= damage;
            Debug.Log("Player Health: " + Health);
            PlayerAnimation anim = GetComponent<PlayerAnimation>();
            if (anim != null) anim.PlayHit();

            if (Health <= 0)
            {
                Die();
            }
        }

        public override void Die()
        {
            isDead = true;
            Debug.Log("Player.Die() called");

            MovementScript movement = GetComponent<MovementScript>();
            if (movement != null) movement.enabled = false;

            Rigidbody rb = GetComponent<Rigidbody>();
            if (rb != null) rb.linearVelocity = Vector3.zero;

            GameManager gm = FindFirstObjectByType<GameManager>();
            if (gm != null)
            {
                gm.LoseGame();
            }
            else
            {
                Debug.Log("No GameManager found");
            }
        }
    }
    
}