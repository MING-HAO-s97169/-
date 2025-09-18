using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class PlayingUI : MonoBehaviour
{
    [Header("UI介面")]
    public Sprite Noequipment; //無裝備時的圖
    public Sprite[] EquipmentSprite; //裝備序列圖
    public GameObject MainWeaponUI; //主武器圖(裝備中)
    public GameObject SecondWeaponUI; //次武器圖(未裝備)
    public GameObject Equipment1UI; //裝備一圖
    public GameObject Equipment2UI; //裝備二圖
    public GameObject BagUI; //背包UI介面

    [Header("玩家裝備")]
    public GameObject Weapon1; //武器一
    public GameObject Weapon2; //武器二
    public GameObject Equipment1; //裝備一
    public GameObject Equipment2; //裝備二

    void Update()
    {
        var wp1 = Weapon1.transform.GetChild(0).GetComponent<EquipmentPower>();
        var wp2 = Weapon2.transform.GetChild(0).GetComponent<EquipmentPower>();
        var eq1 = Equipment1.transform.GetChild(0).GetComponent<EquipmentPower>();
        var eq2 = Equipment2.transform.GetChild(0).GetComponent<EquipmentPower>();

        if (PlayingController.Bagopen == true)
        {
            BagOpen();
        }

        //以下皆為如果沒有裝備會顯示空裝圖，有則顯示圖片
        if (wp1 == null)
        {
            MainWeaponUI.GetComponent<Image>().sprite = Noequipment;
        }

        if (wp2 == null)
        {
            SecondWeaponUI.GetComponent<Image>().sprite = Noequipment;  
        }


        if (eq1 == null)
        {
            Equipment1UI.GetComponent<Image>().sprite = Noequipment;
        }
        else
        {
            Equipment1UI.GetComponent<Image>().sprite = EquipmentSprite[eq1.ID];
        }

        if (eq2 == null)
        {
            Equipment2UI.GetComponent<Image>().sprite = Noequipment;
        }
        else
        {
            Equipment2UI.GetComponent<Image>().sprite = EquipmentSprite[eq2.ID];
        }

        //根據目前裝備的武器改變UI上武器順序
        if (wp1 != null && wp2 == null)
        {
            MainWeaponUI.GetComponent<Image>().sprite = EquipmentSprite[wp1.ID];
        }
        if (wp1 != null && wp2 != null)
        { 
            if (Weapon1.activeInHierarchy && !Weapon2.activeInHierarchy)
            {
                MainWeaponUI.GetComponent<Image>().sprite = EquipmentSprite[wp1.ID];
                SecondWeaponUI.GetComponent<Image>().sprite = EquipmentSprite[wp2.ID];     
            }
            else if (Weapon2.activeInHierarchy && !Weapon1.activeInHierarchy)
            {
                MainWeaponUI.GetComponent<Image>().sprite = EquipmentSprite[wp2.ID];
                SecondWeaponUI.GetComponent<Image>().sprite = EquipmentSprite[wp1.ID];
            }
            else if(!Weapon1.activeInHierarchy && !Weapon2.activeInHierarchy)
            {
                return;
            }        
        }        
    }
    public void BagOpen()
    {
            Bagicon.BagGetNew = false;
            PlayingController.Bagopen = true;
            Time.timeScale = 0;
            BagUI.SetActive(true);
    }
}
