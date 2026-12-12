// Written by Jordan Ng

using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;


// The main menu. Starts the game scene or quits.

public class MainMenu : MonoBehaviour
{
    public Button startButton;
    public Button quitButton;
    public string gameSceneName = "Island_Graybox";   // must match the game scene's name exactly

    void Start()
    {
        // Arriving from the pause or lose screen can leave the game frozen,
        // muted or with a hidden cursor, so reset all three
        Time.timeScale = 1f;
        AudioListener.pause = false;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        startButton.onClick.AddListener(StartGame);
        quitButton.onClick.AddListener(QuitGame);
    }

    public void StartGame()
    {
        SceneManager.LoadScene(gameSceneName);
    }

    public void QuitGame()
    {
        Application.Quit();   // only works in a built game, not in the editor
    }
}