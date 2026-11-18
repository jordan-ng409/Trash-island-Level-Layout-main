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
            
            Vector3 pos = available[index].position;

            // Shoot a ray down from above and place the part on whatever it hits
            RaycastHit hit;
            if (Physics.Raycast(pos + Vector3.up * 50f, Vector3.down, out hit, 200f, ~0, QueryTriggerInteraction.Ignore))
            {
                pos = hit.point + Vector3.up * 0.5f;   // half a unit above the ground
            }

            Instantiate(partPrefab, pos, Quaternion.identity);

            available.RemoveAt(index);          // can't pick the same point twice
        }
    }
}