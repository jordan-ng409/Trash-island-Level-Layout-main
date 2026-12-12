// Written by Jordan Ng

using UnityEngine;


// Makes a plane part glow brighter as the player gets closer, with a gentle pulse
// so the player can spot it in the dark.

public class PartGlow : MonoBehaviour
{
    public Light glowLight;           // the Point Light on the part
    public float glowRange = 15f;     // the part starts to glow inside this distance
    public float minIntensity = 0f;   // brightness when the player is far away
    public float maxIntensity = 3f;   // brightness when the player is right next to it
    public float pulseSpeed = 3f;
    public float pulseAmount = 0.3f;  // how much the glow pulses (0.3 = 30 percent)

    Transform player;
    float pulseOffset;

    void Start()
    {
        // A prefab can't hold a reference to a scene object, so find the player when the game starts
        GameObject playerObject = GameObject.FindGameObjectWithTag("Player");
        if (playerObject != null) player = playerObject.transform;

        // A random starting point in the pulse (a full cycle is 2 x PI) so the parts don't all pulse in sync
        pulseOffset = Random.value * Mathf.PI * 2f;
    }

    void Update()
    {
        if (player == null || glowLight == null) return;

        float distance = Vector3.Distance(transform.position, player.position);

        // 0 when the player is at or beyond glowRange, 1 when right on top of the part
        float closeness = 1f - Mathf.Clamp01(distance / glowRange);

        // Lerp blends between the two brightness values using closeness (0 gives min, 1 gives max)
        float baseIntensity = Mathf.Lerp(minIntensity, maxIntensity, closeness);

        // Sin swings between -1 and 1, so this multiplier swings between (1 - pulseAmount) and (1 + pulseAmount)
        float pulse = 1f + Mathf.Sin(Time.time * pulseSpeed + pulseOffset) * pulseAmount;

        glowLight.intensity = baseIntensity * pulse;
    }
}