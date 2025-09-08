using System;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MenuController : MonoBehaviour
{
    [SerializeField] private bool arOrVR = false;
    [SerializeField] private bool nativeOrFmod = false;

    [SerializeField] private Button start;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        start.onClick.AddListener(StartScene);
    }

    public void SetArOrVR(Boolean value)
    {
        arOrVR = value;
    }

    public void SetNativeOrFMOD(Boolean value)
    {
        nativeOrFmod = value;
    }

    public void StartScene()
    {
        // AR com native comp
        if(!arOrVR && !nativeOrFmod)
        {
            SceneManager.LoadScene(2);
            return;
        }

        // AR with FMOD
        if (!arOrVR && nativeOrFmod)
        {
            SceneManager.LoadScene(1);
            return;
        }

        // VR with native comp
        if (arOrVR && !nativeOrFmod)
        {
            SceneManager.LoadScene(4);
            return;
        }

        // VR with FMOD
        if (arOrVR && nativeOrFmod)
        {
            SceneManager.LoadScene(3);
            return;
        }
    }
}
