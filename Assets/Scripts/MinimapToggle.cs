// Written by Jordan Ng

using UnityEngine;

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
        // The map only works while playing and not paused
        bool canShow = Time.timeScale > 0f && gameManager.state == GameState.Playing;

        if (canShow && Input.GetKeyDown(KeyCode.M))
        {
            gameManager.mapOpens++;
        }

        minimap.SetActive(canShow && Input.GetKey(KeyCode.M));
    }
}