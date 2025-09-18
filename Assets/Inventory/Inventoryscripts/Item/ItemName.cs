using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ItemName : MonoBehaviour
{
    //(很重要)
    public static bool randomvalue = true; //生成時是否產生隨機數值
    
    //將Json資料轉為二維陣列
    public ArrayList items = new ArrayList();
    public ArrayList itemsCols;
    

    public string ItemType;

    public int min; //武器最低稀有度
    public int choose; //最終選擇的稀有度
    private int[] weight = new int[5]{100,90,6,3,1}; //權重各機率
    public int salelimited1; //商店販售物限制低點
    public int salelimited2; //商店販售物限制高點
    public int equipint; //身上裝備取得的choose

    public int ID;
    public string Name;
    public int Attack;
    public int Price;
    public string Text;
    public int Quality;
    public int HP;
    public int MaterialA;
    public int MaterialB;
    public int MaterialC;

    //權重計算
    private int GetRandPersonalityType(int[] array, int Totalweight)
    {
        int rand = Random.Range(1, Totalweight + 1);
        int tmp = 0;
        for (int w = 0; w < array.Length; w++)
        {
            tmp += array[w];
            if (rand < tmp)
            {
                return w;
            }
        }
        return 0;
    }
    private void Awake()
    {
        int wps = ReadEquipment.weaponlist.Weapons.Length;
        int eqs = ReadEquipment.equipmentlist.Equipments.Length;
        int Qt = GetRandPersonalityType(weight, 200); //取得權重值
        int[] TheQuality = new int[5] {min, min+1,min+2,min+3,min+4}; //稀有度陣列

        for (int i = 0; i < wps; i++)
        {
            itemsCols = new ArrayList();
            itemsCols.Add(ReadEquipment.weaponlist.Weapons[i].ID);
            itemsCols.Add(ReadEquipment.weaponlist.Weapons[i].Name);
            itemsCols.Add(ReadEquipment.weaponlist.Weapons[i].Attack);
            itemsCols.Add(ReadEquipment.weaponlist.Weapons[i].Price);
            itemsCols.Add(ReadEquipment.weaponlist.Weapons[i].Text);
            itemsCols.Add(ReadEquipment.weaponlist.Weapons[i].Quality);
            itemsCols.Add(ReadEquipment.weaponlist.Weapons[i].HP);
            itemsCols.Add(ReadEquipment.weaponlist.Weapons[i].MaterialA);
            itemsCols.Add(ReadEquipment.weaponlist.Weapons[i].MaterialB);
            itemsCols.Add(ReadEquipment.weaponlist.Weapons[i].MaterialC);
            items.Add(itemsCols);
        }
        for (int j = 0; j < eqs; j++)
        {
            itemsCols = new ArrayList();
            itemsCols.Add(ReadEquipment.equipmentlist.Equipments[j].ID);
            itemsCols.Add(ReadEquipment.equipmentlist.Equipments[j].Name);
            itemsCols.Add(ReadEquipment.equipmentlist.Equipments[j].Attack);
            itemsCols.Add(ReadEquipment.equipmentlist.Equipments[j].Price);
            itemsCols.Add(ReadEquipment.equipmentlist.Equipments[j].Text);
            itemsCols.Add(ReadEquipment.equipmentlist.Equipments[j].Quality);
            itemsCols.Add(ReadEquipment.equipmentlist.Equipments[j].HP);
            itemsCols.Add(ReadEquipment.equipmentlist.Equipments[j].MaterialA);
            itemsCols.Add(ReadEquipment.equipmentlist.Equipments[j].MaterialB);
            itemsCols.Add(ReadEquipment.equipmentlist.Equipments[j].MaterialC);
            items.Add(itemsCols);
        }

        if (randomvalue == true) //可隨機生成數值時才執行
        { 
            choose = TheQuality[Qt]; //取得真正的稀有度
            if (gameObject.CompareTag("Weapon1") || gameObject.CompareTag("Equipment1"))
            {
                ID = (int)((ArrayList)items[choose])[0];
                Name = (string)((ArrayList)items[choose])[1];
                Attack = (int)((ArrayList)items[choose])[2];
                Price = (int)((ArrayList)items[choose])[3];
                Text = (string)((ArrayList)items[choose])[4];
                Quality = (int)((ArrayList)items[choose])[5];
                HP = (int)((ArrayList)items[choose])[6];
                MaterialA = (int)((ArrayList)items[choose])[7];
                MaterialB = (int)((ArrayList)items[choose])[8];
                MaterialC = (int)((ArrayList)items[choose])[9];
            }
            if (gameObject.CompareTag("Sale") || gameObject.CompareTag("Special"))
            {
                int[] sale = new int[] { 0, 5, 10, 15, 20, 25, 30, 35, 40}; //武器/裝備總列表
                min = sale[Random.Range(salelimited1, salelimited2)]; //區分該格賣的物品是否是武器/裝備/兩者皆有
                TheQuality = new int[5] { min, min + 1, min + 2, min + 3, min + 4 }; //稀有度
                choose = TheQuality[Qt]; //最終稀有度(算過權重)

                ID = (int)((ArrayList)items[choose])[0];
                Name = (string)((ArrayList)items[choose])[1];
                Attack = (int)((ArrayList)items[choose])[2];
                Price = (int)((ArrayList)items[choose])[3];
                Text = (string)((ArrayList)items[choose])[4];
                Quality = (int)((ArrayList)items[choose])[5];
                HP = (int)((ArrayList)items[choose])[6];
                MaterialA = (int)((ArrayList)items[choose])[7];
                MaterialB = (int)((ArrayList)items[choose])[8];
                MaterialC = (int)((ArrayList)items[choose])[9];
            }
        }
        if (gameObject.CompareTag("Create"))
        {
            int[] sale = new int[] { 0, 5, 10, 15, 20, 25, 30, 35, 40 }; //武器/裝備總列表
            min = sale[Random.Range(salelimited1, salelimited2)]; //區分該格賣的物品是否是武器/裝備/兩者皆有
            TheQuality = new int[5] { min, min + 1, min + 2, min + 3, min + 4 }; //稀有度
            choose = TheQuality[Qt]; //最終稀有度(算過權重)

            ID = (int)((ArrayList)items[choose])[0];
            Name = (string)((ArrayList)items[choose])[1];
            Attack = (int)((ArrayList)items[choose])[2];
            Price = (int)((ArrayList)items[choose])[3];
            Text = (string)((ArrayList)items[choose])[4];
            Quality = (int)((ArrayList)items[choose])[5];
            HP = (int)((ArrayList)items[choose])[6];
            MaterialA = (int)((ArrayList)items[choose])[7];
            MaterialB = (int)((ArrayList)items[choose])[8];
            MaterialC = (int)((ArrayList)items[choose])[9];
        }
    }
}
