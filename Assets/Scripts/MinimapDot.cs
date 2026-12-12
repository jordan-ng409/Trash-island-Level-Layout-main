// Written by Jordan Ng

using UnityEngine;


// Moves a dot over the minimap image to show where the player is in the world in realtime

public class MinimapDot : MonoBehaviour
{
    public Transform player;
    public RectTransform mapImage;    // the maze image on the Canvas
    public RectTransform dot;         // the small dot inside it
    public Vector2 worldMin = new Vector2(150f, 150f);   // world position of the maze's corner (X and Z)
    public float worldSize = 200f;                       // width and depth of the maze in world units

    void Update()
    {
        // Convert the player's world position into a 0 to 1 position across the maze.
        // 0 is the maze's near corner and 1 is the far corner, on both axes.
        float u = (player.position.x - worldMin.x) / worldSize;
        float v = (player.position.z - worldMin.y) / worldSize;

        // Clamping keeps the dot on the map if the player walks outside the maze
        u = Mathf.Clamp01(u);
        v = Mathf.Clamp01(v);

        // anchoredPosition is measured from the image's center, so subtract 0.5
        // to shift the 0-to-1 range into -0.5 to 0.5, then scale it to the image size in pixels
        dot.anchoredPosition = new Vector2((u - 0.5f) * mapImage.rect.width,
                                           (v - 0.5f) * mapImage.rect.height);
    }
}