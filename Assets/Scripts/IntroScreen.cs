// Written by Jordan Ng

using UnityEngine;

// The mission screen shown at the start. It waits for the player to press Space,
// fades out, and then starts the game.

public class IntroScreen : MonoBehaviour
{
    public GameManager gameManager;
    public CanvasGroup panel;       // a CanvasGroup lets us fade the whole panel with one alpha value
    public float fadeSpeed = 0.5f;  // alpha lost per second, so 0.5 takes about 2 seconds to fade out

    bool fading = false;

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            fading = true;
        }

        if (fading)
        {
            // Multiplying by Time.deltaTime makes the fade take the same real time at any frame rate
            panel.alpha -= fadeSpeed * Time.deltaTime;

            if (panel.alpha <= 0f)
            {
                // The game only starts counting time and allowing pauses once the intro is gone
                gameManager.state = GameState.Playing;
                gameObject.SetActive(false);
            }
        }
    }
}