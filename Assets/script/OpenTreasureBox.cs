using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class OpenTreasureBox : MonoBehaviour
{
    public GameObject Open; //開啟提示鍵
    [Header("戰利品列表")]
    public GameObject[] Preasure;
    private AudioSource Opensound;
    private bool isopening = false; //是否正在打開中

    private void Start()
    {
        Opensound = GetComponent<AudioSource>();
    }
    // Update is called once per frame
    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.E) && Open.activeInHierarchy == true && !isopening)
        {
            isopening = true;
            Opensound.Play();
            Invoke(nameof(OpenBox),0.5f);
        }
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.tag == "Player")
        {
            Open.SetActive(true);
        }
    }
    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.gameObject.tag == "Player")
        {
           Open.SetActive(false);
        }
    }
    void OpenBox()
    {
        Instantiate(Preasure[Random.Range(0, Preasure.Length)], transform.position, transform.rotation);
        Destroy(this.gameObject);
    }
}
