
using UnityEngine;

public class CameraModeSwitch : MonoBehaviour
{
    public bool firstPerson = true;

    public GameObject thirdPersonCamera;   // PlayerFollowCamera
    public GameObject firstPersonCamera;   // FirstPersonCamera
    public GameObject playerModel;         // the model child, hidden in first person

    void Start()
    {
        Apply();
    }

    void Update()
    {
        // Optional: press V to flip between views while testing
        if (Input.GetKeyDown(KeyCode.V))
        {
            firstPerson = !firstPerson;
            Apply();
        }
    }

    void Apply()
    {
        thirdPersonCamera.SetActive(!firstPerson);
        firstPersonCamera.SetActive(firstPerson);
        playerModel.SetActive(!firstPerson);
    }
}