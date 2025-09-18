using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class Ending : MonoBehaviour
{
    public GameObject EndScroller; //製作名單滑軌
    private void Start()
    {
        EndScroller.GetComponent<Scrollbar>().value = 1;
    }
    // Update is called once per frame
    void Update()
    {
        EndScroller.GetComponent<Scrollbar>().value -= 0.05f * Time.deltaTime;
        if (EndScroller.GetComponent<Scrollbar>().value <= 0f || Input.GetKeyDown(KeyCode.Escape))
        {
            SceneManager.LoadScene(1);
        }
    }
}
