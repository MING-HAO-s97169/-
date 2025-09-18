using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class gressWheel : MonoBehaviour
{
    int i;
    int j;
    //GameObject
    public GameObject Boss;
    public GameObject Player;
    //轉向
    Vector3 dir;
    //各變數
    public float radian;
    public float speed;
    public float damage;
    public float lifeTime;
    public float distance;

    private void OnEnable()
    {
        i = Random.Range(2,4);
        j = Random.Range(2,4);
    }
    void Start()
    {
        Player = GameObject.Find("player");
        Boss = GameObject.Find("BossTexture");
        dir = this.transform.localScale;
        lifeTime = 4.0f;
        speed = 30.0f;
    }

    void Update()
    {
        this.transform.position += new Vector3(speed * Time.deltaTime * Mathf.Sin(radian + lifeTime*i), speed * Time.deltaTime * Mathf.Cos(radian + lifeTime * j), 0);
        lifeTime -= Time.deltaTime;
        if (lifeTime <= 0)
        {
            Destroy(gameObject);
        }
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.tag == "Player")
        {
            gura.ishurt = true;
            HealthController.currentHealth -= damage;
        }
    }
}
