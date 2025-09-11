using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.XR;
public class TransitionController : MonoBehaviour
{
    public bool controlMenu = false;
    public bool changedStatus = false;
    public bool isLeft = false;
    private List<InputDevice> devices = new List<InputDevice>();

    private void Start()
    {
        transform.GetChild(0).gameObject.SetActive(false);
    }
    private void Update()
    {
#if UNITY_EDITOR
        if (Input.GetKeyDown(KeyCode.M)) // Y button pressed
        {
            if (SceneManager.GetActiveScene().buildIndex != 0)
            {
                if (!changedStatus)
                {
                    controlMenu = !controlMenu;
                    gameObject.SetActive(controlMenu);
                    changedStatus = true;
                    Invoke("ChangeStatus", .3f);
                }
            }
        }
#else
        InputDeviceCharacteristics leftHandCharacteristics = InputDeviceCharacteristics.Left | InputDeviceCharacteristics.Controller;
        InputDevices.GetDevicesWithCharacteristics(leftHandCharacteristics, devices);
        devices[0].TryGetFeatureValue(CommonUsages.secondaryButton, out bool Ybutton);
        if (Ybutton) // Y button pressed
        {
            if (SceneManager.GetActiveScene().buildIndex != 0)
            {
                if (!changedStatus)
                {
                    controlMenu = !controlMenu;
                    gameObject.SetActive(controlMenu);
                    changedStatus = true;
                    Invoke("ChangeStatus", .3f);
                }
            }
        }
#endif
    }

    private void ChangeStatus()
    {
        changedStatus = !changedStatus;
    }

    public void LoadScene(int value)
    {
        SceneManager.LoadScene(value);
    }
}
