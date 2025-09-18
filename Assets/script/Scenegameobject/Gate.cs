using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Gate : MonoBehaviour
{
    private bool GoNext; //前往下個場景
    public int SceneNext; //下個場景編號
    public GameObject InterDoor; //按E進入門
    private Animator animator; //動畫

    private void Start()
    {
        InterDoor.SetActive(false);
        GoNext = false;
        animator = GetComponent<Animator>();
    }

    private void Update()
    {
        animator.SetBool("GoNext", GoNext);
        if (GoNext && Input.GetKeyDown(KeyCode.E))
        {
            LordingBar.NextScene = SceneNext;
            SceneManager.LoadScene(2);
        }
        if (Input.GetKey(KeyCode.C) && Input.GetKeyDown(KeyCode.L))
        {
            gura.canmoving = true;
            gura.canjumping = true;
            gura.canattacking = true;
            LordingBar.NextScene = SceneNext;
            SceneManager.LoadScene(2);
        }
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.tag == "Player")
        {
            InterDoor.SetActive(true);
            GoNext = true;
        }
    }
    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.gameObject.tag == "Player")
        {
            InterDoor.SetActive(false);
            GoNext = false;
        }
    }
}
