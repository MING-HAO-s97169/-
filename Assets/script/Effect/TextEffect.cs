using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class TextEffect : MonoBehaviour
{
    public Text start;
    
       void Start()
    {
        start = GetComponent<Text>();
           //0.5秒後，每隔0.5秒再度執行
        InvokeRepeating("showHideStart", 0.5f, 0.5f);
    }

    void showHideStart()
    {
        //文字閃現
        if (start.text == "")
        { 
            start.text = "按下任意鍵繼續";
        }
        else
        { 
           start.text = "";
        }                      
    }
    

}
