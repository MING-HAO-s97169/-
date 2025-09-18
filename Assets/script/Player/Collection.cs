using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

//此腳本一定要放在主角上!!!此腳本一定要放在主角上!!!
public class Collection : MonoBehaviour
{

    public GameObject Weapon1; //主武器
    public GameObject Weapon2; //次武器
    public GameObject Equipment1; //裝備1
    public GameObject Equipment2; //裝備2
    public GameObject EquipmentChangeText; //裝備更換文字提示
    public GameObject MainWeaponChangeText; //主武器更換文字提示
    public GameObject SecondWeaponChangeText; //武器2更換文字提示
    public GameObject[] Equipment; //可攻擊武器Prefab
    private AudioSource audioSource; //音效控制
    public AudioClip Coinsound; //金錢音效

    //背包內

    public static int Coin;
    public static int Wood;
    public static int Green;
    public static int Leaf;

    //蒐集狀態機
    private bool Canget = false; //是否可取得狀態
    private bool thisisweapon; //這是武器
    private bool thisisequipment; //這是裝備
    private bool Getweapon1 = false; //是否可取得武器一
    private bool Getweapon2 = false; //是否可取得武器二
    private bool Getequipment1 = false; //是否可取得裝備一
    private bool Getequipment2 = false; //是否可取得裝備二

    private void Start()
    {
        Coin = 0;
        Wood = 0;
        Green = 0;
        Leaf = 0;
        audioSource = GetComponent<AudioSource>();
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.R) && Input.GetKey(KeyCode.C))
        {
            audioSource.clip = Coinsound;
            audioSource.Play();
            Coin += 10;
            Wood += 10;
            Green += 10;
            Leaf += 10;
        }
        if (Canget == true) //處於可取得狀態時
        {
            if (thisisequipment)
            {
                EquipmentChangeText.SetActive(true);
            }

            if (thisisweapon && Weapon1.transform.GetChild(0).GetComponent<EquipmentPower>() != null && Weapon2.transform.GetChild(0).GetComponent<EquipmentPower>() == null)
            {
                MainWeaponChangeText.SetActive(false);
                SecondWeaponChangeText.SetActive(true);
            }
            else if (thisisweapon)
            {
                SecondWeaponChangeText.SetActive(false);
                MainWeaponChangeText.SetActive(true);
            }

            if (Input.GetKeyDown(KeyCode.E))
            {
                if (Weapon1.activeInHierarchy)
                {
                    if (Weapon1.transform.GetChild(0).GetComponent<EquipmentPower>() == null)
                    {
                        Getweapon1 = true;
                    }
                    else if (Weapon1.transform.GetChild(0).GetComponent<EquipmentPower>() != null && Weapon2.transform.GetChild(0).GetComponent<EquipmentPower>() == null)
                    {
                        Getweapon2 = true;
                    }
                    else
                    {
                        Getweapon1 = true;
                    }
                }
                else if (Weapon2.activeInHierarchy)
                {
                    Getweapon2 = true;
                }
                else
                {
                    return;
                }
            }
            if (Input.GetKeyDown(KeyCode.Alpha3))
            {
                Getequipment1 = true;
            }
            if (Input.GetKeyDown(KeyCode.Alpha4))
            {
                Getequipment2 = true;
            }
        }
        else
        {
            thisisequipment = false;
            thisisweapon = false;
            EquipmentChangeText.SetActive(false);
            MainWeaponChangeText.SetActive(false);
            SecondWeaponChangeText.SetActive(false);
        }
    }

    //玩家碰到特定名字道具時
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("attackpos"))
        {
            return;
        }
        if (collision.CompareTag("Collectable"))
        {
            Destroy(collision.gameObject);
            if (collision.gameObject.GetComponent<ItemName>().ItemType == "Coin")
            {
                audioSource.clip = Coinsound;
                audioSource.Play();
                Coin++;     
            }
            if (collision.gameObject.GetComponent<ItemName>().ItemType == "Wood")
            {
                audioSource.clip = Coinsound;
                audioSource.Play();
                Wood++;
            }
            if (collision.gameObject.GetComponent<ItemName>().ItemType == "Leaf")
            {
                audioSource.clip = Coinsound;
                audioSource.Play();
                Leaf++;
            }
            if (collision.gameObject.GetComponent<ItemName>().ItemType == "Green")
            {
                audioSource.clip = Coinsound;
                audioSource.Play();
                Green++;
            }
            if (collision.gameObject.GetComponent<ItemName>().ItemType == "Heart")
            {
                audioSource.clip = Coinsound;
                audioSource.Play();
                HealthController.currentHealth += 50;
            }
        }
        if (collision.CompareTag("Weapon1"))
        {
            thisisweapon = true;
            thisisequipment = false;
        }
        if (collision.CompareTag("Equipment1"))
        {
            thisisweapon = false;
            thisisequipment = true;
        }
        if (collision.CompareTag("Weapon1") || collision.CompareTag("Equipment1")) //進入可取得狀態
        {
            Canget = true;
        }
    }
    private void OnTriggerStay2D(Collider2D collision)
    {
        if (collision.GetComponent<ItemName>() != null)
        {
            var Id = collision.GetComponent<ItemName>().ID;
            var ATK = collision.GetComponent<ItemName>().Attack;
            var Name = collision.GetComponent<ItemName>().Name;
            var Text = collision.GetComponent<ItemName>().Text;
            var Quality = collision.GetComponent<ItemName>().Quality;
            var HP = collision.GetComponent<ItemName>().HP;
            var Equip = Equipment[Id].GetComponent<EquipmentPower>();

            //裝備武器一
            if (collision.CompareTag("Weapon1") && Getweapon1 == true) //Tag是武器且可取得武器一時
            {
                Destroy(Weapon1.transform.GetChild(0).gameObject); //原裝備武器消失
                Equip.ID = Id;
                Equip.Attack = ATK;
                Equip.Name = Name;
                Equip.Text = Text;
                Equip.Quality = Quality;
                Equip.HP = HP;
                Instantiate(Equipment[Id], Weapon1.transform); //裝備新武器
                Bagicon.BagGetNew = true;
                thisisweapon = false;
                Destroy(collision.gameObject);
            }
            //裝備武器二
            if (collision.CompareTag("Weapon1") && Getweapon2 == true) //Tag是武器且可取得武器二時
            {
                Destroy(Weapon2.transform.GetChild(0).gameObject); //原裝備武器消失
                Equip.ID = Id;
                Equip.Attack = ATK;
                Equip.Name = Name;
                Equip.Text = Text;
                Equip.Quality = Quality;
                Equip.HP = HP;
                Instantiate(Equipment[Id], Weapon2.transform); //裝備新武器
                Bagicon.BagGetNew = true;
                thisisweapon = false;
                Destroy(collision.gameObject);
            }
            if (collision.CompareTag("Equipment1") && Getequipment1 == true) //Tag是裝備且可取得裝備一時
            {
                Destroy(Equipment1.transform.GetChild(0).gameObject); //原裝備消失
                Equip.ID = Id;
                Equip.Attack = ATK;
                Equip.Name = Name;
                Equip.Text = Text;
                Equip.Quality = Quality;
                Equip.HP = HP;
                Instantiate(Equipment[Id], Equipment1.transform); //裝備新裝備
                Bagicon.BagGetNew = true;
                thisisequipment = false;
                Destroy(collision.gameObject);
                //HealthController.BuffATK = ATK;
            }
            if (collision.CompareTag("Equipment1") && Getequipment2 == true) //Tag是裝備且可取得裝備二時
            {
                Destroy(Equipment2.transform.GetChild(0).gameObject); //原裝備消失
                Equip.ID = Id;
                Equip.Attack = ATK;
                Equip.Name = Name;
                Equip.Text = Text;
                Equip.Quality = Quality;
                Equip.HP = HP;
                Instantiate(Equipment[Id], Equipment2.transform); //裝備新裝備
                Bagicon.BagGetNew = true;
                thisisequipment = false;
                Destroy(collision.gameObject);
            }
        }
        
    }
    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Weapon1") || collision.CompareTag("Equipment1"))
        {
            Canget = false;
            Getweapon1 = false;
            Getweapon2 = false;
            Getequipment1 = false;
            Getequipment2 = false;
            thisisweapon = false;
            thisisequipment = false;
        }
    }
}
