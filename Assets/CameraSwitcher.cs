using UnityEngine;

public class CameraSwitcher : MonoBehaviour
{
    public Camera thirdPersonCamera;
    public Camera firstPersonCamera;
    public KeyCode switchKey = KeyCode.E;

    private bool isThirdPersonActive = true;

    void Start()
    {
        ActivateThirdPerson();
    }

    void Update()
    {
        if (Input.GetKeyDown(switchKey))
        {
            isThirdPersonActive = !isThirdPersonActive;

            if (isThirdPersonActive)
                ActivateThirdPerson();
            else
                ActivateFirstPerson();
        }
    }

    void ActivateThirdPerson()
    {
        thirdPersonCamera.enabled = true;
        firstPersonCamera.enabled = false;
    }

    void ActivateFirstPerson()
    {
        thirdPersonCamera.enabled = false;
        firstPersonCamera.enabled = true;
    }
}
