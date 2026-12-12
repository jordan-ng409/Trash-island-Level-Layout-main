// Written by Jordan Ng

using UnityEngine;

// Lets the player find the dog by touching it. The dog then starts following the player.

public class DogPickup : MonoBehaviour
{
    public GameManager gameManager;

    DogFollow dogFollow;
    bool found = false;

    void Awake()
    {
        dogFollow = GetComponent<DogFollow>();
    }

    void OnTriggerEnter(Collider other)
    {
        if (found) return;   // only the first touch counts

        if (other.CompareTag("Player"))
        {
            found = true;
            gameManager.FindDog();
            dogFollow.StartFollowing(other.transform);
        }
    }
}