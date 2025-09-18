using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class BossHealthBar : MonoBehaviour
{
    public Image BossHealthImage;
    private float MaxHealth;
    private float CurrentHealth;
    // Start is called before the first frame update
    void Start()
    {
       CurrentHealth = CurrentHealth = GetComponent<EnemyValue>().Enemyhealth;
       MaxHealth = CurrentHealth;
    }

    // Update is called once per frame
    void Update()
    {
        CurrentHealth = GetComponent<EnemyValue>().Enemyhealth;
        BossHealthImage.fillAmount = CurrentHealth / MaxHealth;   
    }
}
