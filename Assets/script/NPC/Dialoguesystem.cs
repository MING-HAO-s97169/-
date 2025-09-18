using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class Dialoguesystem : MonoBehaviour
{
    //打字音效
    private AudioSource audioSource;

    [Header("UI組件")]
    public Text Dialoguetext; //UI顯示文字
    public Image Faceimage; //UI顯示頭像
    public GameObject Nexttext; //繼續對話提示

    [Header("文本文件")]
    public static TextAsset Textfile; //對話文檔
    public int Textindex; //句子序號
    private float Textspeed = 0.08f; //文字播放速度
    bool Textfinished; //打字是否結束
    bool PassText; //跳過打字

    [Header("頭像")]
    public Sprite face01; //主角頭像
    public static Sprite face02; //NPC頭像

    [Header("特殊事件")]
    public GameObject StoreUI; //商店
    public GameObject Item; //掉落物品

    List<string> textlist = new List<string>();
    // Start is called before the first frame update
    private void OnEnable() //每次對話重新調用一次
    {
        audioSource = GetComponent<AudioSource>();
        Nexttext.SetActive(false);
        gura.canmoving = false;
        gura.canjumping = false;
        gura.canattacking = false;
        GetTextFronFile(Textfile);
        Textfinished = true;
        StartCoroutine(SetTextUI());
    }
    // Update is called once per frame
    void Update()
    {
        //對話結束關閉對話框
        if (Input.GetKeyDown(KeyCode.Space) && Textindex == textlist.Count)
        {
            gameObject.SetActive(false);
            gura.canmoving = true;
            gura.canjumping = true;
            gura.canattacking = true;
            Textindex = 0;
            return;
        }
        //開始下一段對話/快速跑完該對話
        if (Input.GetKeyDown(KeyCode.Space))
        {
            if (Textfinished && !PassText)
            {
                Nexttext.SetActive(false);
                StartCoroutine(SetTextUI());
            }
            else if (!Textfinished && !PassText)
            {
                PassText = true;
            }
        }
    }
    // 將文檔內對話按句排列並添加
    void GetTextFronFile(TextAsset file)
    {
        textlist.Clear();
        Textindex = 0;
        var Linedata = file.text.Split('\n');
        foreach (var Line in Linedata)
        {
            textlist.Add(Line);
        }
    }
    //協程(特定文字事件/自動跑完對話)
    IEnumerator SetTextUI()
    {
        Textfinished = false;
        Dialoguetext.text = "";
        switch (textlist[Textindex])
        {
            case"A\r":
                Faceimage.sprite = face01;
                Textindex++;
                break;
            case"B\r":
                Faceimage.sprite = face02;
                Textindex++;
                break;
            case "NextScene":
                SceneManager.LoadScene(2);
                gameObject.SetActive(false);
                break;
            case "S\r":
                StoreUI.SetActive(true);
                Textindex++;
                break;
            case "I\r":
                Instantiate(Item, new Vector3(-10f, -2f, 0),Quaternion.identity);
                Textindex++;
                break;
            case "E\r":
                BossDie.bossdie = true;
                Textindex++;
                break;

        }
        int letter = 0;
        while (!PassText && letter < textlist[Textindex].Length - 1)
        {
            Dialoguetext.text += textlist[Textindex][letter];
            if (textlist[Textindex][letter].ToString() != " ")
            {
                audioSource.Play();
            }
            letter++;
            yield return new WaitForSeconds(Textspeed);
        }
        Dialoguetext.text = textlist[Textindex];
        Nexttext.SetActive(true);
        PassText = false;
        Textfinished = true;
        Textindex++;       
    }
}
