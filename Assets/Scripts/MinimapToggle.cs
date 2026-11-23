// Written by Jordan Ng

using UnityEngine;

public class MinimapToggle : MonoBehaviour
{
    public GameObject minimap;      // the MinimapImage object (PlayerDot is its child)

    void Start()
    {
        minimap.SetActive(false);   // hidden until M is pressed
    }

    void Update()
    {
        // Show only while M is held, and never while the game is paused
        bool show = Input.GetKey(KeyCode.M) && Time.timeScale > 0f;
        minimap.SetActive(show);
    }
}