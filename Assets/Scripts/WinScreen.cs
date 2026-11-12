// Written by Jordan Ng

using NUnit.Framework.Constraints;
using UnityEngine;

public class WinScreen : MonoBehaviour
{
    public CanvasGroup panel;

    // GameManager calls this when the player wins

    public AudioSource sound;
    public void Show()
    {
        panel.alpha = 1;              // fully visible right away
        gameObject.SetActive(true);   // turn the panel on
        sound.Play();
        
    }
}
