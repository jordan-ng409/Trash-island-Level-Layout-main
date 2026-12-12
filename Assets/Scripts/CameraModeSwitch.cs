// Written by Jordan Ng

using UnityEngine;


// Switches between first-person and third-person views when V is pressed.
// Only one camera is active at a time, and the player's model is hidden in first person
// so the camera doesn't see the inside of the character's head.

public class CameraModeSwitch : MonoBehaviour
{
    public bool firstPerson = true;   // the view the game starts in

    public GameObject thirdPersonCamera;   // PlayerFollowCamera
    public GameObject firstPersonCamera;   // FirstPersonCamera
    public GameObject playerModel;         // the model child, hidden in first person

    void Start()
    {
        Apply();
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.V))
        {
            firstPerson = !firstPerson;
            Apply();
        }
    }

    // Turns the right camera and the player's model on or off to match the current view
    void Apply()
    {
        thirdPersonCamera.SetActive(!firstPerson);
        firstPersonCamera.SetActive(firstPerson);
        playerModel.SetActive(!firstPerson);
    }
}