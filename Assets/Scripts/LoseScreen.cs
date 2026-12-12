// Written by Jordan Ng

using UnityEngine;
using UnityEngine.SceneManagement;

// The death screen. It shows for a few seconds, then returns the player to the main menu.

public class LoseScreen : MonoBehaviour
{
    public CanvasGroup panel;
    public float secondsBeforeMenu = 4f;
    public string menuSceneName = "MainMenu";   // must match the menu scene's name exactly

    float timer;
    bool showing = false;

    // GameManager calls this when the player dies
    public void Show()
    {
        panel.alpha = 1f;
        gameObject.SetActive(true);
        timer = secondsBeforeMenu;
        showing = true;
    }

    void Update()
    {
        if (!showing) return;

        timer -= Time.deltaTime;

        if (timer <= 0f)
        {
            showing = false;

            // These settings carry over between scenes, so reset them before leaving.
            // Otherwise the menu could open frozen, silent or with a hidden cursor.
            Time.timeScale = 1f;
            AudioListener.pause = false;
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;

            SceneManager.LoadScene(menuSceneName);
        }
    }
}