//Written by Jordan Ng

using UnityEngine;
using TMPro;


public enum GameState { Intro, Playing, Won, Lost }

public class GameManager : MonoBehaviour
{
    public GameState state = GameState.Intro;
    public int partsCollected = 0;
    public int totalParts = 5;
    public bool hasDog = false;
    public bool requireDog = false;

    public int partsForDog = 3;        // how many parts before the dog appears
    public GameObject dog;             // the dog object in the scene
    bool dogSpawned = false;
    bool readyToReturn = false;
    public TextMeshProUGUI partsText;
    public TextMeshProUGUI messageText;
    public ObjectiveManager objectiveManager;

    float messageTimer = 0f;           // counts down so messages disappear

    void Start()
    {
        UpdatePartsText();
        messageText.text = "";
        dog.SetActive(false);          // hide the dog until we have enough parts
    }

    void Update()
    {
        // Clear the message after a few seconds
        if (messageTimer > 0)
        {
            messageTimer = messageTimer - Time.deltaTime;
            if (messageTimer <= 0)
            {
                messageText.text = "";
            }
        }
    }

    public void CollectPart()
    {
        partsCollected++;
        UpdatePartsText();

        // Spawn the dog once we reach the target (only once)
        if (partsCollected >= partsForDog && !dogSpawned)
        {
            dogSpawned = true;
            dog.SetActive(true);
            ShowMessage("Oh? You hear barking! Your dog is on the island!");
            objectiveManager.CompleteObjective();
        }

        // All parts found, but the dog hasn't been found yet
        if (partsCollected >= totalParts && !hasDog)
        {
            objectiveManager.SetText("You must find your dog");
        }

        CheckReadyToReturn();
    }

    public void FindDog()
    {
        hasDog = true;
        ShowMessage("You have reunited with your dog.");

        // Dog found first, so parts are still missing
        if (partsCollected < totalParts)
        {
            objectiveManager.SetText("Find the last few parts of the plane");
        }

        CheckReadyToReturn();
    }

    // Moves to "Return to the ship" only when BOTH are done
    void CheckReadyToReturn()
    {
        if (hasDog && partsCollected >= totalParts && !readyToReturn)
        {
            readyToReturn = true;
            objectiveManager.CompleteObjective();   // objective now says "Return to the ship"
        }
    }

    void UpdatePartsText()
    {
        partsText.text = "Parts: " + partsCollected + "/" + totalParts;
    }

    public void ShowMessage(string message)
    {
        messageText.text = message;
        messageTimer = 4f;             // show for 4 seconds
    }


    public void WinGame()
    {
        state = GameState.Won;
        objectiveManager.CompleteObjective();   // moves to "Escape!"
        messageText.text = "You escaped the island!";
        messageTimer = 0f;             // keep the win message on screen
    }
}
