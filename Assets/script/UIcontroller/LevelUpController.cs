using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;


public class LevelUpController : MonoBehaviour
{
    private AudioSource LevelUpMusic;
    public GameObject LevelUpUI;
    // Start is called before the first frame update
    private void OnEnable()
    {
        LevelUpMusic = GetComponent<AudioSource>();
        LevelUpMusic.Play();
    }

    //按下Space離開LevelUp畫面繼續遊戲
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            Time.timeScale = 1f;
            PlayingController.canPlayingController = true;
            LevelUpUI.SetActive(false);
        }
    }
}
