// Written by Jordan Ng 

using System.Collections.Generic;
using UnityEngine;

public class PartSpawner : MonoBehaviour
{
    public GameObject partPrefab;
    public Transform[] spawnPoints;
    public int partsToSpawn = 5;

    void Start()
    {
        // Copy the array into a List so we can remove points once they're used
        List<Transform> available = new List<Transform>(spawnPoints);

        for (int i = 0; i < partsToSpawn; i++)
        {
            if (available.Count == 0) break;   // ran out of spawn points

            int index = Random.Range(0, available.Count);
            Instantiate(partPrefab, available[index].position, Quaternion.identity);
            available.RemoveAt(index);          // can't pick the same point twice
        }
    }
}