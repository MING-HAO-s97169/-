using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class DialogueUIController : MonoBehaviour
{
    public GameObject SayButton;
    public GameObject DialogueUI;
    public TextAsset Text;
    public TextAsset Text2;
    public Sprite Face;
    public void Update()
    {
        if (Input.GetKeyDown(KeyCode.E) && SayButton.activeInHierarchy == true)
        {
            if (Text != null)
            { 
                Dialoguesystem.Textfile = Text;
                Dialoguesystem.face02 = Face;
                SayButton.SetActive(false);
                DialogueUI.SetActive(true);
                Text = null;
            }
            else
            {
                Dialoguesystem.Textfile = Text2;
                Dialoguesystem.face02 = Face;
                SayButton.SetActive(false);
                DialogueUI.SetActive(true);
            }

        }
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.tag == "Player" && DialogueUI.activeInHierarchy == false)
        {
            SayButton.SetActive(true);
        }
    }
    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.gameObject.tag == "Player")
        {
            SayButton.SetActive(false);
        }
    }
}
