using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

//血條、經驗值、攻擊力及玩家等級計算，在場景建一個空物件放進去就好
public class HealthController : MonoBehaviour
{
    static public float StartHealth; //初始HP總值
    static public float maxHealth; //Max HP
    static public float currentHealth; //Now HP
    static public float BuffHP; //Buff HP
    public Image Healthblood; //血條
    
    static public float maxExp = 800; //Max EXP
    static public float currentExp; //Now EXP
    public Image EXPfill; //EXP條
   
    static public float currentATK; //Now ATK
    static public float StartATK; //初始攻擊力
    static public float weaponAtk; //Weapon ATK
    static public float BuffATK; //Buff effect ATK
    static public float LevelATK; //Level Up ATK
    
    static public float currentPlayerLevel; //現在的玩家等級
    
    public GameObject DeadUI; //死亡UI
    public Text DeadSceneText; //在第幾關死亡的文字

    //等級提升音效
    private AudioSource LevelUpMusic;

    private void Start()
    {
        //初始化時的血量、EXP、等級
        StartHealth = 1000;
        StartATK = 100;
        BuffATK = 0;
        LevelATK = 0;
        BuffHP = 0;
        maxHealth = StartHealth;
        currentHealth = maxHealth;
        currentExp = 0;
        currentPlayerLevel = 1;

        LevelUpMusic = GetComponent<AudioSource>();
    }
   
    void Update()
    {
        maxHealth =  StartHealth + BuffHP;
        currentATK = (StartATK + (weaponAtk + LevelATK) + BuffATK);
        //攻擊力低點極限
        if (currentATK <= 0)
        {
            currentATK = 1;
        }
        //即時性更新血量
        Healthblood.fillAmount = currentHealth / maxHealth;
        //即時性更新EXP
        EXPfill.fillAmount = currentExp / maxExp;
        //血量極限
        if (maxHealth <= 0)
        {
            maxHealth = 1;
        }
        if (currentHealth > maxHealth)
        {
            currentHealth = maxHealth;
        }
        //死亡
        if (currentHealth <= 0)
        {
            currentHealth = 0;
            gura.isdie = true;
            PlayingController.canPlayingController = false;
            Invoke("Die", 0.9f);
        }
        //EXP充滿時升級
        if (currentExp >= maxExp)
        {
            LevelUpMusic.Play();
            currentExp = currentExp - maxExp;
            //EXPfill.fillAmount = 0;
            currentPlayerLevel += 1;
            StartHealth -= 100;
            LevelATK += 50;
            if (maxHealth <= 0)
            {
                maxHealth = 1;
            }
            maxHealth = Mathf.Ceil(maxHealth);
            currentHealth = maxHealth;
        }
    }
    //以下為死亡時會發生的事(請注意遊玩的場景(Scene)的名字一定要改)
    void Die()
    {
        DeadUI.SetActive(true);
        DeadSceneText.text = "你存活至" + SceneManager.GetActiveScene().name + "關";
    }
    //public void Hurt()
    //{
       //currentHealth -= 100;
      // HPAmount();
    //}
}
