using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class LordingBar : MonoBehaviour
{
    private Image Lording;
    private float timer;
    private float alltime = 2;
    public static int NextScene; //下個場景編號
    private bool Cannextscene; //是否可進入下個場景
    private AsyncOperation async; //異步讀取場景
    void Start()
    {
        DontDestroy.ChangePlayerPosition = true;
        Time.timeScale = 1f;
        if (NextScene == 3)
        {
            GetComponent<AudioSource>().Play();
        }
       Cannextscene = false;
       timer = 0;
       Lording = GetComponent<Image>();
       StartCoroutine(LordScene());
    }
     
    private void Update()
    {
        //圖片載入
        timer += Time.deltaTime;
        Lording.fillAmount = Mathf.Lerp(0, 1, timer / alltime);
        if (timer >= alltime)
        {
            Cannextscene = true;
        }
    }
    IEnumerator LordScene()
    {
        async = SceneManager.LoadSceneAsync(NextScene);
        async.allowSceneActivation = false;
        while (!async.isDone)
        {
            if (Cannextscene == true)
            {
                DontDestroy.ChangePlayerPosition = false;
                async.allowSceneActivation = true;
            }
            yield return null;
        }
    }
}