// Written by Jordan Ng

using UnityEngine;

public class PartGlow : MonoBehaviour
{
    public Light glowLight;           // the Point Light on the part
    public float glowRange = 15f;     // the part starts to glow inside this distance
    public float minIntensity = 0f;   // brightness when the player is far away
    public float maxIntensity = 3f;   // brightness when the player is right next to it
    public float pulseSpeed = 3f;
    public float pulseAmount = 0.3f;  // how much the glow pulses (0.3 = 30 percent)

    Transform player;
    float offset;

    void Start()
    {
        // A prefab can't hold a reference to a scene object, so find the player when the game starts
        GameObject p = GameObject.FindGameObjectWithTag("Player");
        if (p != null) player = p.transform;

        // A random offset so the parts don't all pulse in sync
        offset = Random.value * 6.28f;
    }

    void Update()
    {
        if (player == null || glowLight == null) return;

        float distance = Vector3.Distance(transform.position, player.position);

        // 0 when far away, 1 when right on top of the part
        float closeness = 1f - Mathf.Clamp01(distance / glowRange);

        float baseIntensity = Mathf.Lerp(minIntensity, maxIntensity, closeness);
        float pulse = 1f + Mathf.Sin(Time.time * pulseSpeed + offset) * pulseAmount;

        glowLight.intensity = baseIntensity * pulse;
    }
}