using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class DeadController : MonoBehaviour
{
    void Start()
    {
        Time.timeScale = 0;
        LordingBar.NextScene = 1;
    }
    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
         Time.timeScale = 1f;
         PlayingController.canPlayingController = true;
         SceneManager.LoadScene(2);
        }
    }
}
