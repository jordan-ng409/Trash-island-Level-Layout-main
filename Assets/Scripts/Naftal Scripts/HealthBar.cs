// Written by Naftal

using UnityEngine;
using UnityEngine.UI;
using TrashIsland;

// Shows the player's health on a slider and changes its color as health drops.
// The slider's Max Value should match the player's starting health (100).

public class HealthBar : MonoBehaviour
{
    const int HighHealth = 60;   // above this the bar is green
    const int LowHealth = 30;    // at or below this the bar is red

    public Player playerObject;   // the Player object
    public Slider healthBar;      // the health slider
    public Image healthFill;      // the Fill image inside the slider

    void Update()
    {
        if (playerObject == null) return;

        int health = playerObject.Health;
        healthBar.value = health;
        healthFill.color = GetHealthColor(health);
    }

    Color GetHealthColor(int health)
    {
        if (health > HighHealth) return Color.green;
        if (health > LowHealth) return Color.yellow;
        return Color.red;
    }
}