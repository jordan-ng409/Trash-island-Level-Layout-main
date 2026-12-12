// Written by Jordan Ng

using UnityEngine;

// Shows the minimap while M is held, and counts how many times the player opens it
// (shown on the win screen).

public class MinimapToggle : MonoBehaviour
{
    public GameObject minimap;
    public GameManager gameManager;

    void Start()
    {
        minimap.SetActive(false);
    }

    void Update()
    {
        // The map only works while playing and not paused (timeScale is 0 when paused)
        bool canShow = Time.timeScale > 0f && gameManager.state == GameState.Playing;

        // GetKeyDown is true only on the frame the key is first pressed,
        // so holding M counts as one open, not one per frame
        if (canShow && Input.GetKeyDown(KeyCode.M))
        {
            gameManager.mapOpens++;
        }

        minimap.SetActive(canShow && Input.GetKey(KeyCode.M));
    }
}