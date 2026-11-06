//Written by Jordan Ng

using UnityEngine;

public class IntroScreen : MonoBehaviour
{
    public GameManager gameManager;
    public CanvasGroup panel;
    public float fadeSpeed = 0.5f;

    bool fading = false;

    void Update()
    {
        // Wait for the player to press Space
        if (Input.GetKeyDown(KeyCode.Space))
        {
            fading = true;
        }

        if (fading)
        {
            panel.alpha = panel.alpha - fadeSpeed * Time.deltaTime;

            if (panel.alpha <= 0)
            {
                gameManager.state = GameState.Playing;
                gameObject.SetActive(false);
            }
        }
    }
}
 