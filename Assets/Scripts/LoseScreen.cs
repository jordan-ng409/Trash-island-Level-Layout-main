using UnityEngine;
using UnityEngine.SceneManagement;

public class LoseScreen : MonoBehaviour
{
    public CanvasGroup panel;
    public float secondsBeforeMenu = 4f;
    public string menuSceneName = "MainMenu";   // must match your menu scene's name exactly

    float timer;
    bool showing = false;

    // GameManager calls this when the player is caught
    public void Show()
    {
        panel.alpha = 1;
        gameObject.SetActive(true);
        timer = secondsBeforeMenu;
        showing = true;
    }

    void Update()
    {
        if (!showing) return;

        timer = timer - Time.deltaTime;

        if (timer <= 0f)
        {
            showing = false;

            // Undo anything that might still be set
            Time.timeScale = 1f;
            AudioListener.pause = false;
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;

            SceneManager.LoadScene(menuSceneName);
        }
    }
}