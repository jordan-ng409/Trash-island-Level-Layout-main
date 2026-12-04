// Written By Jordan Ng

using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class PauseMenu : MonoBehaviour
{
    public GameObject pausePanel;
    public GameManager gameManager;

    public Button resumeButton;
    public Button mainMenuButton;
    public Button quitButton;

    bool Clicked(Button button, Vector2 mouse)
    {
        RectTransform rect = button.GetComponent<RectTransform>();
        return RectTransformUtility.RectangleContainsScreenPoint(rect, mouse, null);
    }

    bool isPaused = false;

    void Start()
    {
        pausePanel.SetActive(false);   // hidden at the start

        // Connect the buttons to their methods
        resumeButton.onClick.AddListener(Resume);
        mainMenuButton.onClick.AddListener(GoToMainMenu);
        quitButton.onClick.AddListener(QuitGame);
    }

    void Update()
    {
        if (isPaused)
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }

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

    public void Pause()
    {
        // No pausing on the intro or win screens
        if (gameManager.state == GameState.Won || gameManager.state == GameState.Lost || gameManager.state == GameState.Intro) return;

        isPaused = true;
        pausePanel.SetActive(true);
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
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    public void GoToMainMenu()
    {
        Time.timeScale = 1f;   // always reset before loading a scene
        AudioListener.pause = false;
        SceneManager.LoadScene("Main_Menu");
    }

    public void QuitGame()
    {
        Application.Quit();   // only works in a built game
    }
}
