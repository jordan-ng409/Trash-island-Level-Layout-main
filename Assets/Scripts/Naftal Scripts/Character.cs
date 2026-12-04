using UnityEngine;

namespace TrashIsland
{
    public class Character : MonoBehaviour
    {
        private int health = 100;

        protected Renderer objectRenderer;
        private Color originalColor;

        protected virtual void Start()
        {
            objectRenderer = GetComponentInChildren<Renderer>();

            if (objectRenderer != null)
            {
                originalColor = objectRenderer.material.color;
            }
        }

        public int Health
        {
            get { return health; }
            set { health = Mathf.Max(0, value); }   // never goes below 0
        }

        public void FlashRed()
        {
            if (objectRenderer != null)
            {
                objectRenderer.material.color = Color.red;
                Invoke(nameof(ResetColor), 0.2f);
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
            transform.rotation = Quaternion.Euler(0, 0, 90);
        }
    }
}