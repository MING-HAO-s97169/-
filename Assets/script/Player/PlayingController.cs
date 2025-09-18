using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;


public class PlayingController : MonoBehaviour
{
    public GameObject PauseUI; //暫停選單
    public GameObject StoreUI; //商店選單是否開啟
    public GameObject Playingcontroller; //本控制器自身
    public GameObject Mainskill; //主技能圖
    public GameObject Secondskill; //副技能圖
    //static public float ColdTime; //主技能CD時間
    //static public float ColdTime2;  //副技能CD時間
    //static public float Timer; //主技能計時器
    //static public float Timer2; //副技能計時器
    //public bool CDStartTime = false; //是否開始計算主技能CD 
    //public bool CD2StartTime = false; //是否開始計算副技能CD
    //public Image MainCDimage; //主技能CD遮罩圖片
    //public Image SecondCD; //副技能CD遮罩圖片

    public static bool Bagopen; //背包選單是否開啟
    public static bool canPlayingController = true; //是否可進行PlayingController的動作

    void Start()
    {
        Bagopen = false;
        //MainCDimage.fillAmount = 0;
        //SecondCD.fillAmount = 0;
        PauseUI.SetActive(false);
        StoreUI.SetActive(false);
        Playingcontroller.SetActive(true);
    }

    // Update is called once per frame
    void Update()
    {
        if (canPlayingController)
        {
            //按下Esc開啟暫停選單
            if (Input.GetKeyDown(KeyCode.Escape))
            {
                Pause();
            }

            //按下Tab開啟背包選單
            if (Input.GetKeyDown(KeyCode.Tab) && !StoreUI.activeInHierarchy && !PauseUI.activeInHierarchy)
            {
                Bagopen = true;
            }
            //按下Q開始算主技能CD(做技能動畫用的到)
            //if (Input.GetKeyDown(KeyCode.Q) && CDStartTime == false) 
            {
                // CDStartTime = true;
            }

            //按下E開始算副技能CD(做技能動畫用的到)
            //  if (Input.GetKeyDown(KeyCode.E) && CD2StartTime == false)
            {
                //  CD2StartTime = true;
            }

            //直到主技能CD完才可以下一次主技能CD
            // if (CDStartTime)
            {
                // Timer += Time.deltaTime;
                // MainCDimage.fillAmount = (ColdTime - Timer) / ColdTime;
                // if (Timer >= ColdTime)
                {
                    // MainCDimage.fillAmount = 0;
                    //  Timer = 0;
                    //  CDStartTime = false;
                }

            }

            //直到副技能CD完才可以下一次副技能CD
            //  if (CD2StartTime)
            {
                //  Timer2 += Time.deltaTime;
                //  SecondCD.fillAmount = (ColdTime2 - Timer2) / ColdTime2;
                // if (Timer2 >= ColdTime2)
                {
                    //  SecondCD.fillAmount = 0;
                    //  Timer2 = 0;
                    //  CD2StartTime = false;
                }
            }
        }
    }
    public void Pause()
    {
        if (Bagopen == false && !PauseUI.activeInHierarchy && !StoreUI.activeInHierarchy)
        {
            Time.timeScale = 0;
            PauseUI.SetActive(true);
        }
    }
}