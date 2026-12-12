using UnityEngine;

public class DogAnimation : MonoBehaviour
{
    public Animator animator;
    Vector3 lastPos;

    void Start()
    {
        lastPos = transform.position;
    }

    void Update()
    {
        if (animator == null || Time.deltaTime <= 0f) return;

        Vector3 moved = transform.position - lastPos;
        moved.y = 0f; // ignore up and down from ground snapping
        float speed = moved.magnitude / Time.deltaTime;
        lastPos = transform.position;

        animator.SetFloat("Speed", speed, 0.1f, Time.deltaTime);
    }
}