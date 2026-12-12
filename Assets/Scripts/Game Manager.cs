// Written by Jordan Ng

using UnityEngine;
using TMPro;

public enum GameState { Intro, Playing, Won, Lost }

// The Game manager is the central controller of the game.
// It tracks the game state, collected parts and the dog,
// drives the objective and message text, and triggers the win and lose screens.

public class GameManager : MonoBehaviour
{
    const float MessageDuration = 4f;   // seconds a message stays on screen

    [Header("Game state")]
    public GameState state = GameState.Intro;
    public int partsCollected = 0;
    public int totalParts = 5;
    public bool hasDog = false;
    public float timePlayed = 0f;   // seconds spent playing, shown on the win screen
    public int mapOpens = 0;        // times the minimap was opened, shown on the win screen

    [Header("Dog")]
    public int partsForDog = 3;             // parts needed before the dog appears
    public GameObject dog;                  // starts hidden in the scene
    public float dogGroundOffset = 0.1f;    // raise this if the dog sinks into the ground
    public Transform[] dogSpawnPoints;      // possible dog locations, one is picked at random

    [Header("UI")]
    public TextMeshProUGUI partsText;
    public TextMeshProUGUI messageText;
    public ObjectiveManager objectiveManager;
    public WinScreen winScreen;
    public LoseScreen loseScreen;

    [Header("Audio")]
    public AudioSource audioSource;
    public AudioClip pickupSound;
    public AudioClip dogSpawnSound;
    public AudioClip dogFoundSound;

    bool dogSpawned = false;
    bool readyToReturn = false;
    float messageTimer = 0f;   // counts down so messages disappear on their own

    void Start()
    {
        UpdatePartsText();
        ClearMessage();
        PlaceDogAtRandomSpawnPoint();
    }

    void Update()
    {
        // Count time only while the game is being played
        if (state == GameState.Playing)
        {
            timePlayed += Time.deltaTime;
        }

        if (messageTimer > 0f)
        {
            messageTimer -= Time.deltaTime;
            if (messageTimer <= 0f) ClearMessage();
        }
    }

    // The dog starts hidden at a random spawn point so every run is different
    void PlaceDogAtRandomSpawnPoint()
    {
        if (dogSpawnPoints.Length == 0) return;

        int index = Random.Range(0, dogSpawnPoints.Length);
        dog.transform.position = GroundUtility.SnapToGround(dogSpawnPoints[index].position, dogGroundOffset);
    }

    public void CollectPart()
    {
        partsCollected++;
        UpdatePartsText();
        PlaySound(pickupSound);

        // The dog appears once, when enough parts have been collected
        if (partsCollected >= partsForDog && !dogSpawned)
        {
            dogSpawned = true;
            dog.SetActive(true);
            PlaySound(dogSpawnSound);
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
        PlaySound(dogFoundSound);
        ShowMessage("You have reunited with your dog.");

        // The dog was found first, so some parts are still missing
        if (partsCollected < totalParts)
        {
            objectiveManager.SetText("Find the last few parts of the plane");
        }

        CheckReadyToReturn();
    }

    // Moves the objective on to "Return to the plane" only when both the dog and all parts are found
    void CheckReadyToReturn()
    {
        if (hasDog && partsCollected >= totalParts && !readyToReturn)
        {
            readyToReturn = true;
            objectiveManager.CompleteObjective();
        }
    }

    public void WinGame()
    {
        state = GameState.Won;
        objectiveManager.CompleteObjective();   // moves to "Escape!"
        ClearMessage();                         // the win screen replaces any message
        winScreen.Show(timePlayed, mapOpens);
    }

    public void LoseGame()
    {
        // The lose screen only appears once, and never after winning
        if (state == GameState.Lost || state == GameState.Won) return;

        state = GameState.Lost;
        ClearMessage();
        loseScreen.Show();
    }

    public void ShowMessage(string message)
    {
        messageText.text = message;
        messageTimer = MessageDuration;
    }

    void ClearMessage()
    {
        messageText.text = "";
        messageTimer = 0f;
    }

    void UpdatePartsText()
    {
        partsText.text = "Parts: " + partsCollected + "/" + totalParts;
    }

    // PlayOneShot lets sounds overlap, so quick pickups don't cut each other off
    void PlaySound(AudioClip clip)
    {
        if (clip != null)
        {
            audioSource.PlayOneShot(clip);
        }
    }
}