using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FireBall : MonoBehaviour
{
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

    void Start()
    {
        Player = GameObject.Find("player");
        Boss = GameObject.Find("BossTexture");
        dir = this.transform.localScale;
        lifeTime = 2.0f;
        speed = 20.0f;
    }

    void Update()
    {
        this.transform.position += new Vector3(speed * Time.deltaTime * Mathf.Sin(radian), speed * Time.deltaTime * Mathf.Cos(radian), 0);       
        lifeTime -= Time.deltaTime;
        if (lifeTime<=0)
        {
            Destroy(gameObject);
        }
    }
    public void Move()
    {
        if (Boss.transform.localScale.x < 0)
        {
            transform.localScale = new Vector3(-dir.x, dir.y, dir.z);
        }
        else if (Boss.transform.localScale.x > 0)
        {
            transform.localScale = new Vector3(dir.x, dir.y, dir.z);
        }
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.tag == "Player")
        {
            gura.ishurt = true;
            HealthController.currentHealth -= damage;
            Destroy(this.gameObject);
        }
    }
}
