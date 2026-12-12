// Written by Jordan Ng

using UnityEngine;

public class MinimapDot : MonoBehaviour
{
    public Transform player;
    public RectTransform mapImage;    // the maze image on the Canvas
    public RectTransform dot;         // the small dot inside it
    public Vector2 worldMin = new Vector2(150f, 150f);   // maze corner in world units
    public float worldSize = 200f;                       // maze size in world units

    void Update()
    {
        // Turn the player's world position into a 0 to 1 position on the map
        float u = (player.position.x - worldMin.x) / worldSize;
        float v = (player.position.z - worldMin.y) / worldSize;
        u = Mathf.Clamp01(u);
        v = Mathf.Clamp01(v);

        // Move the dot to that spot on the image
        dot.anchoredPosition = new Vector2((u - 0.5f) * mapImage.rect.width,
                                           (v - 0.5f) * mapImage.rect.height);
    }
}