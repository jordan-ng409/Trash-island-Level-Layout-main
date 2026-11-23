// Written by Jordan Ng

using UnityEngine;
using TMPro;

public class WinScreen : MonoBehaviour
{
    public CanvasGroup panel;
    public TextMeshProUGUI statsText;

    public AudioSource sound;
    public void Show(float timeTaken, int mapOpens)
    {
        int minutes = (int)(timeTaken / 60f);
        int seconds = (int)(timeTaken % 60f);

        string word = "times";
        if (mapOpens == 1) word = "time";

        statsText.text = "Time: " + minutes + ":" + seconds.ToString("00")
                       + "\nMap opened: " + mapOpens + " " + word;

        panel.alpha = 1;
        gameObject.SetActive(true);
        sound.Play();
    }

}
