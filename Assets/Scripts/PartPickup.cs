// Written by Jordan Ng

using UnityEngine;


// Lets the player collect a plane part by touching it. No interact to pickup in this game. 

public class PartPickup : MonoBehaviour
{
    GameManager gameManager;

    void Start()
    {
        // Parts are spawned at runtime, so the manager is found here instead of in the Inspector
        gameManager = FindFirstObjectByType<GameManager>();
    }

    void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player")) return;

        gameManager.CollectPart();

        PlayerAnimation playerAnimation = other.GetComponentInParent<PlayerAnimation>();
        if (playerAnimation != null) playerAnimation.PlayPickup();

        Destroy(gameObject);
    }
}