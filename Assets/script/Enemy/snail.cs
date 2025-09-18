using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class snail : MonoBehaviour
{
    private float health;
    public float speed;
    public float distance;
    private float dazedTime;
    public float startDazedTime;

    private bool movingRight = true;

    public Transform groundDetection;

    private void Start()
    {
        health = 200;
    }
    private void Update()
    {
        transform.Translate(Vector2.right * speed * Time.deltaTime);

        RaycastHit2D groundInfo = Physics2D.Raycast(groundDetection.position,Vector2.down,distance);

        if(groundInfo.collider == false)
        {
            if(movingRight==true)
            {
                transform.eulerAngles = new Vector3(0, -180f, 0);
                movingRight = false;
            }
            else
            {
                transform.eulerAngles = new Vector3(0, 0, 0);
                movingRight = true;
            }
        }
        if(dazedTime<=0)
        {
            speed = -3;
        }
        else
        {
            speed = 0;
            dazedTime -= Time.deltaTime;
        }
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.tag == "attackpos")
        {
            Takedamage();
        }
    }
  
    public void Takedamage()
    {
        dazedTime = startDazedTime;
        health -= HealthController.currentATK;
        Debug.Log("0000");
    }
}
