using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class BagButtonController : MonoBehaviour
{
    //UI介面
    public GameObject BagUI; //背包介面
    public GameObject YouThingUI; //你選擇的裝備的相關資料UI    
    public Text CoinAmount; //錢數量文字
    public Text WoodAmount; //木頭數量文字
    public Text GreenAmount; //葉綠體數量文字
    public Text LeafAmount; //葉子數量文字
    public Text HP; //HP文字
    public Text EXP; //EXP文字
    public Text ATK; //ATK文字
    public Text PlayerLevel; //玩家等級文字

    //按鈕們
    public GameObject LastSelected; //按鈕最後位置
    public GameObject Weapon1Bar; //武器1
    public GameObject Weapon2Bar; //武器2
    public GameObject equipment1Bar; //裝備1
    public GameObject equipment2Bar; //裝備2

    private void OnEnable()
    {
        //清除選擇的對象
        EventSystem.current.SetSelectedGameObject(null);
        //指定一開始的對象
        EventSystem.current.SetSelectedGameObject(Weapon1Bar);
    }

    private void Start()
    {
        
    }

    private void Update()
    {
        //即時性更新血量
        HP.text = "HP: " + HealthController.currentHealth + "/" + HealthController.maxHealth;
        //即時性更新EXP
        EXP.text = "EXP: " + HealthController.currentExp + "/" + HealthController.maxExp;
        //即時性更新攻擊力
        ATK.text = "ATK: " + HealthController.currentATK;
        //即時性更新等級
        PlayerLevel.text = "LV:" + HealthController.currentPlayerLevel;

        if (YouThingUI.activeInHierarchy == true)
        {
            EventSystem.current.sendNavigationEvents = false;
        }
        if (!YouThingUI.activeInHierarchy == true)
        {
            EventSystem.current.sendNavigationEvents = true;
        }
        //按下Tab
        if (Input.GetKeyDown(KeyCode.Tab) && YouThingUI.activeInHierarchy == false)
        {
            Time.timeScale = 1;
            PlayingController.Bagopen = false;
            BagUI.SetActive(false);
        }
        //按下Esc
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (YouThingUI.activeInHierarchy)
            {
                YouThingUI.SetActive(false);
            }
            else
            {
                Time.timeScale = 1;
                PlayingController.Bagopen = false;
                BagUI.SetActive(false);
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

        CoinAmount.text = ": " + Collection.Coin.ToString();
        WoodAmount.text = ": " + Collection.Wood.ToString();
        LeafAmount.text = ": " + Collection.Leaf.ToString();
        GreenAmount.text = ": " + Collection.Green.ToString();

    }
    //點擊裝備框的反應
    public void OpenBar()
    {
        YouThingUI.SetActive(true);
    }
}
