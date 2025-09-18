using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using UnityEngine.EventSystems;

//大量按鈕的控制都在這
public class PauseController : MonoBehaviour
{
    //UI介面
    public GameObject PauseUI; //暫停選單UI
    public GameObject HowPlayUI; //怎麼操作UI
    public GameObject Areyousure; //確定要退出UI
   
    //按鈕
    public GameObject BackGameButton; //繼續遊戲按鈕
    public GameObject HowPlayButton; //如何操作按鈕
    public GameObject BackMenuButton; //回主選單按鈕
    public GameObject Pause; //暫停選單的按鈕 
    public GameObject NoButton; //取消鈕
    public GameObject YesButton; //確定鈕
    public GameObject HowPlayScroller; //如何操作滑軌
    public GameObject LastSelected; //按鈕最後位置

    //音效
    public AudioSource Buttonsound;


    // Start is called before the first frame update
    private void OnEnable()
    {
        //清除選擇的對象
        EventSystem.current.SetSelectedGameObject(null);
        //指定一開始的對象
        EventSystem.current.SetSelectedGameObject(BackGameButton);  
    }
    private void Update()
    {
        //按下Esc
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (HowPlayUI.activeInHierarchy)
            {
                LeaveHowPlayUI();
            }
            else if (Areyousure.activeInHierarchy)
            {
                Buttonsound.Play();
                Areyousure.SetActive(false);
                Pause.SetActive(true);
                EventSystem.current.SetSelectedGameObject(null);
                EventSystem.current.SetSelectedGameObject(BackMenuButton);
            }
            else
            {
                Time.timeScale = 1f;
                PauseUI.SetActive(false);
            }
        }
        //同步按鈕最後的位置
        if (EventSystem.current.currentSelectedGameObject != null)
        {
            LastSelected = EventSystem.current.currentSelectedGameObject;
        }
        //讓滑鼠按鍵失靈
        if (Input.anyKeyDown)
        {
            if (EventSystem.current.currentSelectedGameObject == null)
            {
                EventSystem.current.SetSelectedGameObject(LastSelected);
            }
        }
    }
    public void HowPlay() //如何操作
    {
        HowPlayUI.SetActive(true);
        Buttonsound.Play();
        EventSystem.current.SetSelectedGameObject(null);
        //指定一開始的對象
        EventSystem.current.SetSelectedGameObject(HowPlayScroller);
    }
    public void LeaveHowPlayUI()
    {
        HowPlayScroller.GetComponent<Scrollbar>().value = 1;
        HowPlayUI.SetActive(false);
        //清除選擇的對象
        EventSystem.current.SetSelectedGameObject(null);
        //指定一開始的對象
        EventSystem.current.SetSelectedGameObject(HowPlayButton);
    }
    public void Backgame() //繼續遊戲
    {    
        Buttonsound.Play();
        Time.timeScale = 1f;
        PauseUI.SetActive(false);
    }
    public void Backmenu() //回主選單鈕
    {
        Buttonsound.Play();
        Pause.SetActive(false);
        Areyousure.SetActive(true);
        EventSystem.current.SetSelectedGameObject(null);
        EventSystem.current.SetSelectedGameObject(NoButton);
    }
    public void BackPauseUI() //回暫停畫面的"取消"鈕
    {
        Buttonsound.Play();
        Pause.SetActive(true);
        Areyousure.SetActive(false);
        EventSystem.current.SetSelectedGameObject(null);
        EventSystem.current.SetSelectedGameObject(BackMenuButton);
    }
    public void BackMainmenu() //回主選單的"確定"鈕
    {
        LordingBar.NextScene = 1;
        SceneManager.LoadScene(2);
    }
}
