using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class StoreButtonController : MonoBehaviour
{
    //UI介面
    public GameObject MainStore; //商店UI的主介面
    public GameObject CreateUI; //鍛造介面
    public GameObject StoreUI; //商店UI
    public GameObject BuyUI; //詢問購買視窗
    public GameObject StartCreateUI; //詢問鍛造視窗

    public Text TomatoBossText; //番茄老闆講的話
    public static string SpecialSale; //特賣物名字 
    
    //按鈕系統
    public static GameObject LastSelected; //最後選取的按鈕(防止滑鼠點擊導致按鈕跑位)

    public GameObject SaleWeapon; //武器

    public GameObject SaleEquipment; //裝備

    public GameObject SaleWeapon2; //武器2

    public GameObject SaleEquipment2; //裝備2

    public GameObject SaleSpecial; //特賣

    public GameObject NoBuy; //詢問購買視窗取消
    public GameObject YesBuy; //詢問購買視窗確定

    public GameObject GoCreate; //開啟鍛造頁面按鈕
    public GameObject CreatItem1; //第一個鍛造物
    public GameObject NoCreate; //詢問鍛造視窗取消
    public GameObject YesCreate; //詢問鍛造視窗確定

    //音效
    public AudioSource Buttonsound;
    public AudioSource Buysound;
    private AudioSource StoreMusic;

    [Header("商品列表")]
    public GameObject[] Shop;

    //購買物的數值
    public string Name;
    public int ATK;
    public string Text;
    public int Price;
    public int ID;
    public int Quality;
    public int HP;
    public int Wood;
    public int Green;
    public int Leaf;

    public GameObject Tomatoboss; //番茄老闆

    // Start is called before the first frame update
    private void OnEnable()
    {
        StoreMusic = GetComponent<AudioSource>();
        StoreMusic.Play();
        TomatoBossText.text = "有看到喜歡的嗎?";
        Time.timeScale = 0;
        //清除選擇的對象(按鈕)
        EventSystem.current.SetSelectedGameObject(null);
        //指定一開始的對象(按鈕)
        EventSystem.current.SetSelectedGameObject(SaleWeapon);
    }
    private void Start()
    {
        
    }
    private void Update()
    { 
        //按下Esc
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (CreateUI.activeInHierarchy && !StartCreateUI.activeInHierarchy) //詢問鍛造視窗回到商店主頁面
            {
                Buttonsound.Play();
                CreateUI.SetActive(false);
                MainStore.SetActive(true);
                EventSystem.current.SetSelectedGameObject(GoCreate);
            }
            else if (StartCreateUI.activeInHierarchy) //回到鍛造頁面
            {
                BackTOCreateUI();
            }
            else if (BuyUI.activeInHierarchy) //詢問購買視窗回到商店主頁面
            {
               BackToStoreUI();
            }
            else //關閉商店並回到遊戲
            {
                ItemName.randomvalue = true;
                Time.timeScale = 1;
                StoreUI.SetActive(false);          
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
    // Update is called once per frame
    public void ClickTomatoBoss() //按番茄老闆可看到他說話
    {
        if (TomatoBossText.text == "有看到喜歡的嗎?")
        {
            TomatoBossText.text = "我的商品絕對是\n品質最好的!";
        }
        else if (TomatoBossText.text == "我的商品絕對是\n品質最好的!")
        {
            TomatoBossText.text = "一概賣出\n恕不退貨!";
        }
        else if (TomatoBossText.text == "一概賣出\n恕不退貨!")
        {
            TomatoBossText.text = "想當年我可是很厲害的殺手呢";
        }
        else if (TomatoBossText.text == "想當年我可是很厲害的殺手呢")
        {
            TomatoBossText.text = "今日特賣:\n" + SpecialSale;
        }
        else
        {
            TomatoBossText.text = "有看到喜歡的嗎?";
        }
    }
    public void Buy()
    {
        Buttonsound.Play();
        BuyUI.SetActive(true);
        EventSystem.current.SetSelectedGameObject(NoBuy);
    }
    public void BackToStoreUI()
    {
        Buttonsound.Play();
        BuyUI.SetActive(false);
        EventSystem.current.SetSelectedGameObject(SaleWeapon);
    }
    public void BackTOCreateUI()
    {
        Buttonsound.Play();
        StartCreateUI.SetActive(false);
        EventSystem.current.SetSelectedGameObject(CreatItem1);
    }
    public void Buying() //(很重要)購買物生成
    {
        Name = BuyUI.GetComponent<EquipmentPower>().Name;
        ATK = BuyUI.GetComponent<EquipmentPower>().Attack;
        Text = BuyUI.GetComponent<EquipmentPower>().Text;
        Price = BuyUI.GetComponent<EquipmentPower>().Price;
        ID = BuyUI.GetComponent<EquipmentPower>().ID;
        Quality = BuyUI.GetComponent<EquipmentPower>().Quality;
        HP = BuyUI.GetComponent<EquipmentPower>().HP;
        ItemName.randomvalue = false;
        Shop[ID].GetComponent<ItemName>().Name = Name;
        Shop[ID].GetComponent<ItemName>().Attack = ATK;
        Shop[ID].GetComponent<ItemName>().Text = Text;
        Shop[ID].GetComponent<ItemName>().Price = Price;
        Shop[ID].GetComponent<ItemName>().ID = ID;
        Shop[ID].GetComponent<ItemName>().Quality = Quality;
        Shop[ID].GetComponent<ItemName>().HP = HP;
        Instantiate(Shop[ID],new Vector3(Random.Range((Tomatoboss.transform.position.x)-2, (Tomatoboss.transform.position.x)+2), (Tomatoboss.transform.position.y + 2) , Tomatoboss.transform.position.z),Tomatoboss.transform.rotation);
        Collection.Coin -= Price;
        Buysound.Play();
        BuyUI.SetActive(false);
        EventSystem.current.SetSelectedGameObject(SaleWeapon);
        TomatoBossText.text = "不錯的選擇!";
    }
    public void Creat()
    {
        Buttonsound.Play();
        MainStore.SetActive(false);
        CreateUI.SetActive(true);
        //指定一開始的對象
        EventSystem.current.SetSelectedGameObject(CreatItem1);
    }
    public void ChooseCreateThing()
    {
        Buttonsound.Play();
        StartCreateUI.SetActive(true);
        EventSystem.current.SetSelectedGameObject(NoCreate);
    }
    public void Creating() //(很重要)段造物生成
    {
        ID = StartCreateUI.GetComponent<EquipmentPower>().ID;
        Wood = StartCreateUI.GetComponent<EquipmentPower>().MaterialA;
        Green = StartCreateUI.GetComponent<EquipmentPower>().MaterialB;
        Leaf = StartCreateUI.GetComponent<EquipmentPower>().MaterialC;
        Shop[ID].GetComponent<ItemName>().Name = Name;
        Shop[ID].GetComponent<ItemName>().Attack = ATK;
        Shop[ID].GetComponent<ItemName>().Text = Text;
        Shop[ID].GetComponent<ItemName>().ID = ID;
        Shop[ID].GetComponent<ItemName>().Quality = Quality;
        Shop[ID].GetComponent<ItemName>().HP = HP;
        Shop[ID].GetComponent<ItemName>().MaterialA = Wood;
        Shop[ID].GetComponent<ItemName>().MaterialB = Green;
        Shop[ID].GetComponent<ItemName>().MaterialC = Leaf;
        Instantiate(Shop[ID], new Vector3(Random.Range((Tomatoboss.transform.position.x) - 2, (Tomatoboss.transform.position.x) + 2), (Tomatoboss.transform.position.y + 2), Tomatoboss.transform.position.z), Tomatoboss.transform.rotation);
        Collection.Wood -= Wood;
        Collection.Green -= Green;
        Collection.Leaf -= Leaf;
        Buysound.Play();
        StartCreateUI.SetActive(false);
        CreateUI.SetActive(false);
        MainStore.SetActive(true);
        EventSystem.current.SetSelectedGameObject(SaleWeapon);
        TomatoBossText.text = "不錯的選擇!";
    }
}
