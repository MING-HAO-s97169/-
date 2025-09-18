using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class StartCreate : MonoBehaviour
{
    [Header("UI介面")]
    public GameObject ChooseCreateThingImage; //鍛造的裝備圖
    public GameObject StartCreateUI; //詢問鍛造視窗
    public Text CreateThingText; //鍛造物詳情
    public Text Needsources1Text; //素材一所需數量
    public Text Needsources2Text; //素材二所需數量
    public Text Needsources3Text; //素材三所需數量
    public GameObject NoCreate; //再想想
    public GameObject YesCreate; //確定鍛造
    public Sprite[] CreateThings; //裝備圖片陣列

    private int ID;
    private string Name;
    private string Text;
    private int Quality;
    private int HP;
    private int Wood;
    private int Green;
    private int Leaf;

    // Start is called before the first frame update
    void Start()
    {  
        ID = GetComponent<ItemName>().ID;
        Name = GetComponent<ItemName>().Name;
        Text = GetComponent<ItemName>().Text;
        Quality = GetComponent<ItemName>().Quality;
        HP = GetComponent<ItemName>().HP;
        Wood = GetComponent<ItemName>().MaterialA;
        Green = GetComponent<ItemName>().MaterialB;
        Leaf = GetComponent<ItemName>().MaterialC;
    }

    public void CreateUI()
    {
        var createpower = StartCreateUI.GetComponent<EquipmentPower>();
        createpower.ID = ID;
        createpower.Name = Name;
        createpower.Text = Text;
        createpower.HP = HP;
        createpower.MaterialA = Wood;
        createpower.MaterialB = Green;
        createpower.MaterialC = Leaf;
        ChooseCreateThingImage.GetComponent<Image>().sprite = CreateThings[ID];
        CreateThingText.text = "名稱:" + Name  + "\n介紹:" + Text;
        Needsources1Text.color = new Color(174 / 255f, 227 / 255f, 4 / 255f);
        Needsources2Text.color = new Color(174 / 255f, 227 / 255f, 4 / 255f);
        Needsources3Text.color = new Color(174 / 255f, 227 / 255f, 4 / 255f);
        Needsources1Text.text = Wood.ToString();
        Needsources2Text.text = Green.ToString();
        Needsources3Text.text = Leaf.ToString();
        if (Collection.Wood < Wood || Collection.Green < Green || Collection.Leaf < Leaf)
        {
            if (Collection.Wood < Wood)
            { 
                Needsources1Text.color = new Color(255 / 255f, 0 / 255f, 0 / 255f);
            }
            if (Collection.Green < Green)
            {
                Needsources2Text.color = new Color(255 / 255f, 0 / 255f, 0 / 255f);
            }
            if (Collection.Leaf < Leaf)
            {
                Needsources3Text.color = new Color(255 / 255f, 0 / 255f, 0 / 255f);
            }
            YesCreate.GetComponent<Button>().enabled = false;
        }
        else
        {
            Needsources1Text.color = new Color(174 / 255f, 227 / 255f, 4 / 255f);
            Needsources2Text.color = new Color(174 / 255f, 227 / 255f, 4 / 255f);
            Needsources3Text.color = new Color(174 / 255f, 227 / 255f, 4 / 255f);
            YesCreate.GetComponent<Button>().enabled = true;
        }
    }    
}
