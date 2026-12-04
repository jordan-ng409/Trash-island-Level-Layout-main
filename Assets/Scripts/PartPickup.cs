
//Written by Jordan Ng

using UnityEngine;

public class PartPickup : MonoBehaviour
{
    GameManager gameManager;

    void Start()
    {
    
        gameManager = FindFirstObjectByType<GameManager>();
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            gameManager.CollectPart();
            PlayerAnimation anim = other.GetComponentInParent<PlayerAnimation>();
            if (anim != null) anim.PlayPickup();
            Destroy(gameObject);
        }

    }
}