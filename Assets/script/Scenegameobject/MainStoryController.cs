using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MainStoryController : MonoBehaviour
{
    public int SceneNext; //下個場景編號
    public GameObject DialogueUI;
    public int Time; //文本開啟延遲時間
    public TextAsset Text;
    public Sprite Face;
    // Start is called before the first frame update
    void Start()
    {
        Invoke("StartStory",Time);
    }
    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape) && DialogueUI.activeInHierarchy && SceneNext != 0)
        {
            gura.canmoving = true;
            gura.canjumping = true;
            gura.canattacking = true;
            SceneManager.LoadScene(2);
        }
    }
    // Update is called once per frame
    public void StartStory()
    {
        LordingBar.NextScene = SceneNext;
        Dialoguesystem.face02 = Face;
        Dialoguesystem.Textfile = Text;
        DialogueUI.SetActive(true);
    }
}
