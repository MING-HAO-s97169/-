using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Bagicon : MonoBehaviour
{
    public Sprite Bag; //原背包圖
    public Sprite BagGetNewItem; //背包發光圖
    public static bool BagGetNew; //背包是否拿到新物品
    // Start is called before the first frame update
    void Start()
    {
        BagGetNew = false;
    }

    // Update is called once per frame
    void Update()
    {
        if (BagGetNew == true)
        {
            GetComponent<Image>().sprite = BagGetNewItem;
        }
        if (BagGetNew == false)
        {
            GetComponent<Image>().sprite = Bag;
        }
    }
}
