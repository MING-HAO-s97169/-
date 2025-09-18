using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DropItem : MonoBehaviour
{
    public GameObject Heart; //生命寶石
    public GameObject[] DropItems = new GameObject[4]; //掉落物陣列
    private int[] Dropweight = new int[4] {85, 5, 5, 5}; //掉落物權重
    private int[] Thingweight = new int[6] {1, 3, 15, 30, 50 , 1}; //掉落數量權重
    private int[] things = new int[6] {0,1,2,3,4,5}; //掉落數量
    private int DropQt; //掉落物權重後取得值
    private int ThingsQt; //掉落數量權重後取得值
    //權重計算
    private int GetDropItemRande(int[] array, int Totalweight)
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
    public void Drop()
    {
        var position = GetComponent<Transform>().position;
        var rotation = GetComponent<Transform>().rotation;
        ThingsQt = GetDropItemRande(Thingweight, 100);
        for (int i = 0; i < things[ThingsQt]; i++)
        {
            DropQt = GetDropItemRande(Dropweight, 100); //取得權重值
            Instantiate(DropItems[DropQt], new Vector3(Random.Range(position.x - 1 , position.x + 1), position.y, position.z), rotation);
        }
        Instantiate(Heart, new Vector3(Random.Range(position.x - 1, position.x + 1), position.y, position.z), rotation);
    }
}
