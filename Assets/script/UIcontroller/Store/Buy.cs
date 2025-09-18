using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Buy : MonoBehaviour
{
    public GameObject BuyUI; //購買視窗
    public Text BuyThingText; //購買物詳情
    public Text BuyThingMoneyText; //購買物價格
    public GameObject BuyThingImage; //購買物圖片(商店主頁)
    public GameObject BuyThingImage2; //購買物圖片(確認視窗)
    public GameObject YesBuy; //確定購買
    public Sprite[] BuyThings; //裝備圖片陣列

    private string ItemName;
    private string Name;
    private int ATK;
    private string Text;
    private int Price;
    private int ID;
    private int Quality;
    private int HP;

    private void Start()
    {
        ItemName = GetComponent<ItemName>().ItemType;
        Name = GetComponent<ItemName>().Name;
        ATK = GetComponent<ItemName>().Attack;
        Text = GetComponent<ItemName>().Text;
        Price = GetComponent<ItemName>().Price;
        ID = GetComponent<ItemName>().ID;
        Quality = GetComponent<ItemName>().Quality;
        HP = GetComponent<ItemName>().HP;
        BuyThingImage.GetComponent<Image>().sprite = BuyThings[ID];
        if (gameObject.CompareTag("Special"))
        {
            StoreButtonController.SpecialSale = Name;
            Price /= 2;
        }
    }
    public void BuyThingText_Quality()
    {
        if (Quality == 0)
        {
            BuyThingText.color = new Color(255 / 255f, 255 / 255f, 255 / 255f);
        }
        if (Quality == 1)
        {
            BuyThingText.color = new Color(5 / 255f, 227 / 255f, 17 / 255f);
        }
        if (Quality == 2)
        {
            BuyThingText.color = new Color(5 / 255f, 173 / 255f, 227 / 255f);
        }
        if (Quality == 3)
        {
            BuyThingText.color = new Color(166 / 255f, 71 / 255f, 255 / 255f);
        }
        if (Quality == 4)
        {
            BuyThingText.color = new Color(227 / 255f, 116 / 255f, 5 / 255f);
        }
    }
    // Start is called before the first frame update
    public void BuyUIOpen()
    {
        var salepower = BuyUI.GetComponent<EquipmentPower>();
        salepower.ID = ID;
        salepower.Name = Name;
        salepower.Attack = ATK;
        salepower.Text = Text;
        salepower.Price = Price;
        salepower.Quality = Quality;
        salepower.HP = HP;
        BuyThingMoneyText.color = new Color(174 / 255f, 227 / 255f, 4 / 255f);
        BuyThingImage2.GetComponent<Image>().sprite = BuyThings[ID];
        BuyThingText.text = "名稱:"  + Name +  "\nATK:" + ATK.ToString() + "\nHP:" + HP.ToString() + "\n介紹:" + Text;
        if (gameObject.CompareTag("Sale"))
        {
            BuyThingText_Quality();
            BuyThingMoneyText.text = Price.ToString();
        }
        if (gameObject.CompareTag("Special"))
        {
            BuyThingText_Quality();
            BuyThingMoneyText.text = Mathf.Ceil(Price).ToString();
        }

        if (Collection.Coin < Price)
        {
            BuyThingMoneyText.color = new Color(255 / 255f, 0 / 255f, 0 / 255f);
            YesBuy.GetComponent<Button>().enabled = false;
        }
        else
        {
            BuyThingMoneyText.color = new Color(174 / 255f, 227 / 255f, 4 / 255f);
            YesBuy.GetComponent<Button>().enabled = true;
        }
    }
}
