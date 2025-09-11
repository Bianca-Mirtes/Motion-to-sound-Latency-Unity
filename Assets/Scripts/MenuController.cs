using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using UnityEngine.XR;

public class MenuController : MonoBehaviour
{
    [SerializeField] private Button VRwithNative;
    [SerializeField] private Button VRwithFMOD;
    [SerializeField] private Button ARwithNative;
    [SerializeField] private Button ARwithFMOD;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        VRwithNative.onClick.AddListener(StartSceneVRN);
        ARwithNative.onClick.AddListener(StartSceneARN);
        VRwithFMOD.onClick.AddListener(StartSceneVRF);
        ARwithFMOD.onClick.AddListener(StartSceneARF);
    }

    public void StartSceneVRF()
    {
        SceneManager.LoadScene(3);
    }

    public void StartSceneVRN()
    {
        SceneManager.LoadScene(4);
    }

    public void StartSceneARN()
    {
        SceneManager.LoadScene(2);
    }

    public void StartSceneARF()
    {
        SceneManager.LoadScene(1);
    }
}
