using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Pathfinding;

public class spider : MonoBehaviour
{
    private float health;
    public AIPath aipath;
    // Start is called before the first frame update
    void Start()
    {
        health = 400;
    }

    // Update is called once per frame
    void Update()
    {
        if (aipath.desiredVelocity.x >= 0.01f)
        {
            transform.localScale = new Vector3(-3.1f, 3.5f, 1f);
        }
        else if (aipath.desiredVelocity.x <= -0.01f)
        {
            transform.localScale = new Vector3(3.1f, 3.5f, 1f);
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

        health -= HealthController.currentATK;
        Debug.Log("0000");
    }
}
