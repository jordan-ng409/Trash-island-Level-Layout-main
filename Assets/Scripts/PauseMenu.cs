// Written By Jordan Ng

using UnityEngine;
using UnityEngine.SceneManagement;

public class PauseMenu : MonoBehaviour
{
    public GameObject pausePanel;
    public GameManager gameManager;

    bool isPaused = false;

    void Start()
    {
        pausePanel.SetActive(false);   // hidden at the start
    }

    void Update()
    {
        // Esc or P toggles the menu (P is handy because the editor uses Esc too)
        if (Input.GetKeyDown(KeyCode.Escape) || Input.GetKeyDown(KeyCode.P))
        {
            if (isPaused)
                Resume();
            else
                Pause();
        }
    }

    public void Pause()
    {
        // Don't pause on the win screen
        if (gameManager.state == GameState.Won) return;

        isPaused = true;
        pausePanel.SetActive(true);
        Time.timeScale = 0f;             // freezes physics and anything using Time.deltaTime
        AudioListener.pause = true;      // pauses sounds
        Cursor.lockState = CursorLockMode.None;   // frees the mouse for the buttons
        Cursor.visible = true;
    }

    public void Resume()
    {
        isPaused = false;
        pausePanel.SetActive(false);
        Time.timeScale = 1f;
        AudioListener.pause = false;
        Cursor.lockState = CursorLockMode.Locked;   // movement script locks it
        Cursor.visible = false;
    }

    public void GoToMainMenu()
    {
        Time.timeScale = 1f;             // always reset before loading a scene
        AudioListener.pause = false;
        SceneManager.LoadScene("MainMenu");
    }

    public void QuitGame()
    {
        Application.Quit();              // does nothing inside the editor, only in a built game
    }
}
