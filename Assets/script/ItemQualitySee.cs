using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ItemQualitySee : MonoBehaviour
{
    public GameObject Back;
    private int Quality;
    // Start is called before the first frame update
    void Start()
    {
        Back.SetActive(false);
        Quality = GetComponent<ItemName>().Quality;
    }

    // Update is called once per frame
    void Update()
    {
        if (Quality == 0)
        {
            Back.GetComponent<SpriteRenderer>().color = new Color(255 / 255f, 255 / 255f, 255 / 255f);
        }
        if (Quality == 1)
        {
            Back.GetComponent<SpriteRenderer>().color = new Color(5 / 255f, 227 / 255f, 17 / 255f);
        }
        if (Quality == 2)
        {
            Back.GetComponent<SpriteRenderer>().color = new Color(5 / 255f, 173 / 255f, 227 / 255f);
        }
        if (Quality == 3)
        {
            Back.GetComponent<SpriteRenderer>().color = new Color(166 / 255f, 71 / 255f, 255 / 255f);
        }
        if (Quality == 4)
        {
            Back.GetComponent<SpriteRenderer>().color = new Color(227 / 255f, 116 / 255f, 5 / 255f);
        }
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
                Back.SetActive(true);
        }
    }
    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            Back.SetActive(false);
        }
    }
}
