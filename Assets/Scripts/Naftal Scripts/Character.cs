// Written by Naftal

using UnityEngine;

namespace TrashIsland
{
   
    // Base class for anything with health that can be hurt: the player and the enemies.
    // It provides the health value, a red flash when hit, and a default death.
    // Child classes override Die() to do something different.
    
    public class Character : MonoBehaviour
    {
        private int health = 100;

        protected Renderer objectRenderer;
        private Color originalColor;   // saved so the flash can return to the normal color

        protected virtual void Start()
        {
            // Uses the first renderer found on this object or its children
            objectRenderer = GetComponentInChildren<Renderer>();

            if (objectRenderer != null)
            {
                originalColor = objectRenderer.material.color;
            }
        }

        // A property instead of a public field so health can never go below 0
        public int Health
        {
            get { return health; }
            set { health = Mathf.Max(0, value); }
        }

        // Turns the character red for a moment to show it was hit
        public void FlashRed()
        {
            if (objectRenderer != null)
            {
                objectRenderer.material.color = Color.red;
                Invoke(nameof(ResetColor), 0.2f);   // runs ResetColor after 0.2 seconds
            }
        }

        private void ResetColor()
        {
            if (objectRenderer != null)
            {
                objectRenderer.material.color = originalColor;
            }
        }

        public virtual void Die()
        {
            transform.rotation = Quaternion.Euler(0, 0, 90);   // tip over
        }
    }
}