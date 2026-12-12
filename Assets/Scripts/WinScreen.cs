// Written by Jordan Ng

using UnityEngine;
using TMPro;

// The victory screen. Shows how long the run took and how many times the map was opened.
 
public class WinScreen : MonoBehaviour
{
    public CanvasGroup panel;
    public TextMeshProUGUI statsText;
    public AudioSource sound;

    // Called by GameManager when the player escapes
    public void Show(float timeTaken, int mapOpens)
    {
        // Split the total seconds into minutes and leftover seconds.
        // Casting a float to int drops the decimals, so 125.7 seconds becomes 2 minutes and 5 seconds.
        int minutes = (int)(timeTaken / 60f);
        int seconds = (int)(timeTaken % 60f);   // % gives the remainder after taking out whole minutes

        string word = (mapOpens == 1) ? "time" : "times";

        // ToString("00") pads the seconds with a leading zero, so 5 shows as "05"
        statsText.text = "Time: " + minutes + ":" + seconds.ToString("00")
                       + "\nMap opened: " + mapOpens + " " + word;

        panel.alpha = 1f;
        gameObject.SetActive(true);
        sound.Play();
    }
}