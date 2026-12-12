// Written by Jordan Ng

using System.Collections.Generic;
using UnityEngine;
using TMPro;


// The Objective Manager shows the player's current goal. Objectives are kept in a queue so they appear
// in the order they were added, and the next one is shown when a task is completed.

public class ObjectiveManager : MonoBehaviour
{
    public TextMeshProUGUI objectiveText;

    Queue<string> objectives = new Queue<string>();

    void Awake()
    {
        objectives.Enqueue("Find all the plane parts");
        objectives.Enqueue("Find your dog and the remaining plane parts");
        objectives.Enqueue("Return to the plane");
        objectives.Enqueue("Escape!");

        ShowCurrent();
    }

    // Called by GameManager when the player finishes a task.
    // The last objective stays in the queue so there is always something to show.
    public void CompleteObjective()
    {
        if (objectives.Count > 1)
        {
            objectives.Dequeue();
            ShowCurrent();
        }
    }

    // Shows a custom message without changing the queue, for situations the queue doesn't cover
    // (for example, finding the dog before all the parts)
    public void SetText(string newText)
    {
        objectiveText.text = newText;
    }

    void ShowCurrent()
    {
        objectiveText.text = objectives.Peek();   // the front of the queue is the current objective
    }
}