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
    public float timePlayed = 0f;   // seconds spent playing
    public int mapOpens = 0;        // how many times the minimap was opened

    public int partsForDog = 3;        // how many parts before the dog appears
    public GameObject dog;             // the dog object in the scene

    public float dogGroundOffset = 0.1f;   // raise this if the dog sinks into the ground

    public Transform[] dogSpawnPoints;   // the 4 possible dog locations
    bool dogSpawned = false;
    bool readyToReturn = false;

    // These are the methods for the in-game text
    public TextMeshProUGUI partsText;
    public TextMeshProUGUI messageText;
    public ObjectiveManager objectiveManager;
    public WinScreen winScreen;
    public LoseScreen loseScreen;

    //Audio methods
    public AudioSource audioSource;
    public AudioClip pickupSound;
    public AudioClip dogSpawnSound;
    public AudioClip dogFoundSound;
    float messageTimer = 0f;           // counts down so messages disappear


    void Start()
    {
        UpdatePartsText();
        messageText.text = "";

        // Pick one of the dog spawn points at random and move the dog there
        if (dogSpawnPoints.Length > 0)
        {
            int index = Random.Range(0, dogSpawnPoints.Length);
            Vector3 pos = dogSpawnPoints[index].position;

            // Shoot a ray down from above and place the dog on whatever it hits
            RaycastHit hit;
            if (Physics.Raycast(pos + Vector3.up * 50f, Vector3.down, out hit, 200f, ~0, QueryTriggerInteraction.Ignore))
            {
                pos = hit.point + Vector3.up * dogGroundOffset;
            }

            dog.transform.position = pos;
        }
    }

    void Update()
    {
        // Count time only while the game is being played
        if (state == GameState.Playing)
        {
            timePlayed += Time.deltaTime;
        }

        if (messageTimer > 0)
        {
            messageTimer = messageTimer - Time.deltaTime;
            if (messageTimer <= 0) messageText.text = "";
        }
    }

    public void CollectPart()
    {
        partsCollected++;
        UpdatePartsText();
        PlaySound(pickupSound); //plays on every part including the third

        // Spawn the dog once we reach the target (only once)
        if (partsCollected >= partsForDog && !dogSpawned)
        {
            dogSpawned = true;
            dog.SetActive(true);
            PlaySound(dogSpawnSound);
            PlaySound(pickupSound); // these sounds will play together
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

    // Plays a sound once, and does nothing if no clip is assigned
    void PlaySound(AudioClip clip)
    {
        if (clip != null) // means a missing clip wont cause an error
        {
            audioSource.PlayOneShot(clip); // this lets sounds overlap so quick pickups dont cut each other off. 
        }
    }

    //Condition for winning the game and displays the win screen
    public void WinGame()
    {
        state = GameState.Won;
        objectiveManager.CompleteObjective();   // moves to "Escape!"
        messageText.text = "";                  // clear the message, the win screen replaces it
        messageTimer = 0f;
        winScreen.Show(timePlayed, mapOpens);
    }

    public void LoseGame()
    {
        Debug.Log("LoseGame called. State = " + state);
        // Only happens once, and never after winning
        if (state == GameState.Lost || state == GameState.Won) return;

        state = GameState.Lost;
        messageText.text = "";
        messageTimer = 0f;
        loseScreen.Show();
    }
}


