// Written by Jordan Ng 

using UnityEngine;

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
            gameManager.ShowMessage("The plane needs more parts.");
        }
        else
        {
            gameManager.ShowMessage("You can't leave without your dog.");
        }
    }
}