// Written by Jordan Ng

using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;


// The pause menu. Esc or P opens and closes it, and its buttons resume the game,
// return to the main menu or quit.

public class PauseMenu : MonoBehaviour
{
    public GameObject pausePanel;
    public GameManager gameManager;

    public Button resumeButton;
    public Button mainMenuButton;
    public Button quitButton;

    public string menuSceneName = "Main_Menu";   // must match the main menu scene's name exactly

    bool isPaused = false;

    void Start()
    {
        pausePanel.SetActive(false);   // hidden at the start
    }

    void Update()
    {
        // The cursor can be locked again by other scripts, so keep it free while paused
        if (isPaused)
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }

        // Buttons are detected by checking where the mouse was clicked, because the UI's
        // own click events were not responding reliably with this setup
        if (isPaused && Input.GetMouseButtonDown(0))
        {
            Vector2 mouse = Input.mousePosition;

            if (Clicked(resumeButton, mouse)) Resume();
            else if (Clicked(mainMenuButton, mouse)) GoToMainMenu();
            else if (Clicked(quitButton, mouse)) QuitGame();
        }

        if (Input.GetKeyDown(KeyCode.Escape) || Input.GetKeyDown(KeyCode.P))
        {
            if (isPaused)
                Resume();
            else
                Pause();
        }
    }

    // True if the mouse position is inside the button's rectangle.
    // The camera is null because this canvas draws directly on the screen (Screen Space - Overlay).
    bool Clicked(Button button, Vector2 mouse)
    {
        RectTransform rect = button.GetComponent<RectTransform>();
        return RectTransformUtility.RectangleContainsScreenPoint(rect, mouse, null);
    }

    public void Pause()
    {
        // Pausing only makes sense mid-game, not on the intro, win or lose screens
        if (gameManager.state != GameState.Playing) return;

        isPaused = true;
        pausePanel.SetActive(true);

        // timeScale 0 freezes everything that depends on time (movement, animation, timers).
        // Audio ignores timeScale, so it has to be paused separately.
        Time.timeScale = 0f;
        AudioListener.pause = true;

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    public void Resume()
    {
        isPaused = false;
        pausePanel.SetActive(false);
        Time.timeScale = 1f;
        AudioListener.pause = false;

        // Hand the mouse back to the camera
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    public void GoToMainMenu()
    {
        // timeScale and audio pause survive a scene load, so reset them first,
        // or the menu would start frozen
        Time.timeScale = 1f;
        AudioListener.pause = false;
        SceneManager.LoadScene(menuSceneName);
    }

    public void QuitGame()
    {
        Application.Quit();   // only works in a built game, not in the editor
    }
}