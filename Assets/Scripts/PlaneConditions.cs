// Written by Jordan Ng

using UnityEngine;

// The crashed plane. Wins the game when the player arrives with every part and the dog,
// and otherwise tells the player what is still missing.

public class Ship : MonoBehaviour
{
    public GameManager gameManager;

    void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player")) return;

        bool hasAllParts = gameManager.partsCollected >= gameManager.totalParts;

        if (hasAllParts && gameManager.hasDog)
        {
            gameManager.WinGame();
        }
        else if (!hasAllParts)
        {
            gameManager.ShowMessage("The plane needs more parts."); // Scenario A: you are only missing plane parts
        }
        else
        {
            gameManager.ShowMessage("You can't leave without your dog."); // Scenario B: you have the plane parts but you are missing your dog
        }
    }
}