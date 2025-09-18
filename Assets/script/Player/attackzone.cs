using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public class attackzone : MonoBehaviour
{
    [Header("動畫")]
    private Animator attackani; //武器動畫

    [Header("判斷")]
    public static Collider2D attacktrigger; //攻擊範圍
    public static bool attacking = false; //是否正在攻擊

    private AudioSource audioSource;
    public AudioClip EquipWeapon; //裝備武器時聲
    public AudioClip Weaponsound; //武器聲

    //[Header("攻擊特效")]
    //public ParticleSystem SwordLight;

    private void OnEnable()
    {
        audioSource = GetComponent<AudioSource>();
        audioSource.clip = EquipWeapon;
        audioSource.Play();
        if (attackani != null)
        { 
        attackani.Play("Reset");
        attackani.Update(0);
        AttackingFinish();
        }
        attacking = false;
    }
    private void Start()
    {
        attackani = GetComponent<Animator>();
        attacktrigger = GetComponent<Collider2D>();
    }
    void Update()
    {     
        if(Input.GetKeyDown(KeyCode.K) && gura.canattacking == true && attacking == false)
        {
            attacking = true;
            attackani.SetTrigger("Swing");
            //SwordLight.Play();
        }
    }
    void RepeatAttack()
    {
        if (Input.GetKey(KeyCode.K) && gura.canattacking == true && attacking == false)
        {
            attacking = true;
            attackani.SetTrigger("Swing");
        }
    }
    void AttackingFinish()
    {
        attacking = false;
    }
    void AttackSound()
    {
        audioSource.clip = Weaponsound;
        audioSource.Play();
    }
}
