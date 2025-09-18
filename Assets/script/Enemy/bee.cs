using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Pathfinding;

public class bee : MonoBehaviour
{
    private float health;
    public float distance;
    private float dazedTime;
    public float startDazedTime;
    public AIPath aipath;
    public float speed;
    
    private void Start()
    {
        health = 250;
    }
    void Update()
    {
        
        if(aipath.desiredVelocity.x>=0.01f)
        {
            transform.localScale = new Vector3(-2.3f, 3.3f,1f);
        }
        else if(aipath.desiredVelocity.x<=-0.01f)
        {
            transform.localScale = new Vector3(2.3f, 3.3f, 1f);
        }
        if (dazedTime <= 0)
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
        if (collision.tag == "attackpos" && health >= 0)
        {
            Takedamage();
        }
        if (collision.tag == "attackpos" && health <= 0)
        {
            HealthController.currentExp = HealthController.currentExp + 100;
            Destroy(gameObject);
        }
    }
    public void Takedamage()
    {
        dazedTime = startDazedTime;
        health -= HealthController.currentATK;
        Debug.Log("0000");
    }
      
}
