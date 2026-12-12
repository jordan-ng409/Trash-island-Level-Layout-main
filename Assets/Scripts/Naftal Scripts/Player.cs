// Written by Naftal

using UnityEngine;

namespace TrashIsland
{
    
    // The player character. Handles the melee attack, taking damage and dying.
    // Health and the red hit flash come from Character, and IDamageable lets enemies damage it.
    
    public class Player : Character, IDamageable
    {
        private float attackRange = 3f;
        private int attackDamage = 25;
        private float attackCooldown = 0.5f;   // seconds between punches
        private float nextAttackTime = 0f;     // the earliest time the next punch is allowed

        private bool isDead = false;

        private void Update()
        {
            if (isDead) return;

            // Left click punches, but only once the cooldown from the last punch has passed
            if (Input.GetMouseButtonDown(0) && Time.time >= nextAttackTime)
            {
                nextAttackTime = Time.time + attackCooldown;
                Attack();
            }
        }

        // Damages everything damageable within attackRange.
        // OverlapSphere returns every collider inside a sphere around the player,
        // so the punch hits in all directions instead of only in front.
        private void Attack()
        {
            Collider[] hitObjects = Physics.OverlapSphere(transform.position, attackRange);

            foreach (Collider hit in hitObjects)
            {
                // The sphere also catches the player's own colliders, so skip them
                if (hit.GetComponentInParent<Player>() != null) continue;

                // The collider may be on a child object, so search upward for the IDamageable script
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

            PlayerAnimation playerAnimation = GetComponent<PlayerAnimation>();
            if (playerAnimation != null) playerAnimation.PlayHit();

            if (Health <= 0)
            {
                Die();
            }
        }

        public override void Die()
        {
            isDead = true;

            // Stop the player from moving and cancel any leftover momentum
            MovementScript movement = GetComponent<MovementScript>();
            if (movement != null) movement.enabled = false;

            Rigidbody rb = GetComponent<Rigidbody>();
            if (rb != null) rb.linearVelocity = Vector3.zero;

            GameManager gameManager = FindFirstObjectByType<GameManager>();
            if (gameManager != null)
            {
                gameManager.LoseGame();
            }
        }
    }
}