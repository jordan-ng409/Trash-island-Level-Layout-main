// Written by Jordan Ng

using System.Collections.Generic;
using UnityEngine;

// This code places the plane parts at random spawn points when the game starts.
// Each spawn point is used at most once, so no two parts overlap.

public class PartSpawner : MonoBehaviour
{
    const float HeightAboveGround = 0.5f;   // keeps the glowing part from clipping into the terrain

    public GameObject partPrefab;
    public Transform[] spawnPoints;
    public int partsToSpawn = 5;

    void Start()
    {
        // A List lets us remove each point after it is used
        List<Transform> available = new List<Transform>(spawnPoints);

        for (int i = 0; i < partsToSpawn; i++)
        {
            if (available.Count == 0) break;   // ran out of spawn points

            int index = Random.Range(0, available.Count);
            Vector3 position = GroundUtility.SnapToGround(available[index].position, HeightAboveGround);

            Instantiate(partPrefab, position, Quaternion.identity);
            available.RemoveAt(index);
        }
    }
}