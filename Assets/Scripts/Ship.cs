using UnityEngine;

public class Ship : MonoBehaviour
{
    public GameManager gameManager;

    void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player")) return;

        bool hasAllParts = gameManager.partsCollected >= gameManager.totalParts;
        bool dogOk = !gameManager.requireDog || gameManager.hasDog;

        if (hasAllParts && dogOk)
        {
            gameManager.WinGame();
        }
        else if (!hasAllParts)
        {
            gameManager.ShowMessage("The ship needs more parts.");
        }
        else
        {
            gameManager.ShowMessage("You can't leave without your dog.");
        }
    }
}