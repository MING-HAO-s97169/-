using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using UnityEngine.EventSystems;

public class MainMenuController : MonoBehaviour
{

    //UI介面們
    public GameObject MainUI;  //主選單UI
    public GameObject RuleUI; //故事大綱UI
    public GameObject HowPlayUI; //怎麼操作UI
    public GameObject NewGameButton; //主選單的第一個按鈕
    public GameObject StoryButton; //故事介紹按鈕
    public GameObject HowPlayButton; //如何操作按鈕
    public GameObject HowPlayScroller; //怎麼操作滑軌
    public GameObject RuleScroller; //規則須知滑軌
    public GameObject LastSelected; //按鈕最後位置

    //音效
    public AudioSource Buttonsound;

    //主選單角色動畫
    public Animator menuanimator;

    // Start is called before the first frame update
    void Start()
    {
        //停止動畫(避免一進主選單就看到角色旋轉)
        menuanimator.enabled = false;
        Time.timeScale = 1f;
        //清除選擇的對象
        EventSystem.current.SetSelectedGameObject(null);
        //指定一開始的對象
        EventSystem.current.SetSelectedGameObject(NewGameButton);
    }
    private void Update()
    {
        //按下F看製作名單
        if (Input.GetKeyDown(KeyCode.F) && !RuleUI.activeInHierarchy && !HowPlayUI.activeInHierarchy)
        {
            SceneManager.LoadScene(11);
        }
        //按下Esc
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            Esc();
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
    public void NewGame() //新遊戲
    {
        LordingBar.NextScene = 3;
        SceneManager.LoadScene(2);
    }
    public void Rule() //故事大綱
    {
        RuleUI.SetActive(true);
        Buttonsound.Play();
        //清除選擇的對象
        EventSystem.current.SetSelectedGameObject(null);
        //指定一開始的對象
        EventSystem.current.SetSelectedGameObject(RuleScroller);
    }
    public void HowPlay() //如何操作
    {
        HowPlayUI.SetActive(true);
        Buttonsound.Play();
        EventSystem.current.SetSelectedGameObject(null);
        //指定一開始的對象
        EventSystem.current.SetSelectedGameObject(HowPlayScroller);
    }
    public void RuleBack() //回上一頁
    {
        RuleScroller.GetComponent<Scrollbar>().value = 1;
        RuleUI.SetActive(false);
        //清除選擇的對象
        EventSystem.current.SetSelectedGameObject(null);
        //指定一開始的對象
        EventSystem.current.SetSelectedGameObject(StoryButton);
    }
    public void HowPlayBack() //回上一頁
    {
        HowPlayScroller.GetComponent<Scrollbar>().value = 1;
        HowPlayUI.SetActive(false);
        //清除選擇的對象
        EventSystem.current.SetSelectedGameObject(null);
        //指定一開始的對象
        EventSystem.current.SetSelectedGameObject(HowPlayButton);
    }
    public void ClickMenuCharacter() //點擊主選單主角
    {
        //播放動畫
        if (menuanimator.enabled == false)
        {
            menuanimator.enabled = true;
        }

    }
    public void Exit() //主選單按離開遊戲
    {
        Buttonsound.Play();
        Application.Quit();
    }
    public void Esc() //按Esc觸發回上一頁
    {
        if (RuleUI.activeInHierarchy)
        {
            RuleBack();
        }
        if (HowPlayUI.activeInHierarchy)
        {
            HowPlayBack();
        }
    }
}
