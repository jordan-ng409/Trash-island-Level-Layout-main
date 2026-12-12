using UnityEngine;
using UnityEngine.UI;
using TrashIsland;

public class HealthBar : MonoBehaviour
{
    public Player playerObject;   // your Player parent object
    public Slider healthBar;      // the health slider
    public Image healthFill;      // the Fill image inside the slider

    void Update()
    {
        if (playerObject == null) return;

        healthBar.value = playerObject.Health;
        UpdateHealthBarColor();
    }

    void UpdateHealthBarColor()
    {
        if (playerObject.Health > 60)
        {
            healthFill.color = Color.green;
        }
        else if (playerObject.Health > 30)
        {
            healthFill.color = Color.yellow;
        }
        else
        {
            healthFill.color = Color.red;
        }
    }
}
