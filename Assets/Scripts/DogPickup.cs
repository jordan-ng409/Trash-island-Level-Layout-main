// Written by Jordan Ng 

using UnityEngine;

public class DogPickup : MonoBehaviour
{
    public GameManager gameManager;

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            gameManager.FindDog();
            Destroy(gameObject);
        }
    }
}