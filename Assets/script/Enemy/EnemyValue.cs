using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyValue : MonoBehaviour
{
    public float Enemyhealth; //¦å¶q
    public float EnemyAttack; //§ðÀ»¤O
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.tag == "attackpos" && Enemyhealth >= 0)
        {
            Takedamage();
        }
        if (collision.tag == "Player")
        {
            Attackdamage();
        }
    }
    public void Takedamage()
    {
        Enemyhealth -= HealthController.currentATK;
    }
    public void Attackdamage()
    {
        HealthController.currentHealth -= EnemyAttack;
    }
    void Kill()
    {
        HealthController.currentExp = HealthController.currentExp + 100;
        GetComponent<DropItem>().Drop();
        Destroy(gameObject.transform.parent.gameObject);
        Destroy(gameObject);
    }
}
