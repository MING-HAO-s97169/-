using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Enternextscene : MonoBehaviour
{
    public int SceneNext; //下個場景編號

    private void Update()
    {
        if (Input.GetKey(KeyCode.C) && Input.GetKeyDown(KeyCode.L))
        {
            gura.canmoving = true;
            gura.canjumping = true;
            gura.canattacking = true;
            LordingBar.NextScene = SceneNext;
            SceneManager.LoadScene(2);
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        LordingBar.NextScene = SceneNext;
        SceneManager.LoadScene(2);
    }
}
