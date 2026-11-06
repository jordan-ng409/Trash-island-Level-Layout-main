// Written by Jordan Ng

using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class ObjectiveManager : MonoBehaviour
{
    public TextMeshProUGUI objectiveText;

    // The queue: objectives come out in the order they were added
    Queue<string> objectives = new Queue<string>();

    void Awake()
    {
        objectives.Enqueue("Find all the plane parts");
        objectives.Enqueue("Find your dog and the remaining plane parts");
        objectives.Enqueue("Return to the plane");
        objectives.Enqueue("Escape!");

        ShowCurrent();
    }

    // Called by GameManager when the player finishes a task
    public void CompleteObjective()
    {
        if (objectives.Count > 1)
        {
            objectives.Dequeue();   // remove the finished task
            ShowCurrent();
        }
    }

    public void SetText(string newText)
    {
        objectiveText.text = newText;
    }

    void ShowCurrent()
    {
        objectiveText.text = objectives.Peek();   // look at the front of the line
    }
}