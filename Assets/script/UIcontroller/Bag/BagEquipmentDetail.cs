using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class BagEquipmentDetail : MonoBehaviour
{
    //裝備物詳情視窗
    public Text YouThingUIText; //選擇的裝備詳細資料內的文字
    public GameObject YouThingUIImageG; //選擇的裝備詳細資料內的圖
    public GameObject BagThingImage; //背包內圖片
    public Sprite[] BagThings; //裝備圖片陣列
    public Sprite Noequipment; //無裝備時的圖
    public GameObject Equipment; //對應角色身上的裝備

    //音效
    public AudioSource Buttonsound;
    // Start is called before the first frame update
    private void OnEnable()
    {
        var equipment = Equipment.transform.GetChild(0);
        var equippower = equipment.GetComponent<EquipmentPower>();
        if (equippower == null)
        {
            BagThingImage.GetComponent<Image>().sprite = Noequipment;
        }
        else
        {
            BagThingImage.GetComponent<Image>().sprite = BagThings[equippower.ID];
        }
    }
    public void BagThingText_Quality()
    {
        var equipment = Equipment.transform.GetChild(0);
        var Quality = equipment.GetComponent<EquipmentPower>().Quality;
        if (Quality == 0)
        {
            YouThingUIText.color = new Color(255 / 255f, 255 / 255f, 255 / 255f);
        }
        if (Quality == 1)
        {
            YouThingUIText.color = new Color(5 / 255f, 227 / 255f, 17 / 255f);
        }
        if (Quality == 2)
        {
            YouThingUIText.color = new Color(5 / 255f, 173 / 255f, 227 / 255f);
        }
        if (Quality == 3)
        {
            YouThingUIText.color = new Color(166 / 255f, 71 / 255f, 255 / 255f);
        }
        if (Quality == 4)
        {
            YouThingUIText.color = new Color(227 / 255f, 116 / 255f, 5 / 255f);
        }
    }
    public void YouThingUIOpen()
    {
        var equipment = Equipment.transform.GetChild(0);
        var equippower = equipment.GetComponent<EquipmentPower>();
        Buttonsound.Play();
        if (equippower == null)
        {
            YouThingUIText.text = "無裝備";
            YouThingUIImageG.GetComponent<Image>().sprite = Noequipment;
        }
        else
        {
            BagThingText_Quality();
            YouThingUIText.text = "名稱:" + equippower.Name + "\nATK:" + equippower.Attack.ToString() + "\nHP:" + equippower.HP.ToString() + "\n介紹:" + equippower.Text;
            YouThingUIImageG.GetComponent<Image>().sprite = BagThings[equippower.ID];
        }
    }

}
