using System.Collections;
using System.Collections.Generic;
using UnityEngine;
[System.Serializable]
    public class Weapon
    {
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
}
    [System.Serializable]
    public class WeaponList
    {
        public Weapon[] Weapons;
    }
[System.Serializable]
    public class Equipment
    {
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
    }
    [System.Serializable]
    public class EquipmentList
    {
        public Equipment[] Equipments;
    }
public class ReadEquipment : MonoBehaviour
{
    public TextAsset Itemasset;
    // Start is called before the first frame update   
    public static WeaponList weaponlist = new WeaponList();
    public static EquipmentList equipmentlist = new EquipmentList();
    private void Awake()
    {
        weaponlist = JsonUtility.FromJson<WeaponList>(Itemasset.text);
        equipmentlist = JsonUtility.FromJson<EquipmentList>(Itemasset.text);
    }
}
