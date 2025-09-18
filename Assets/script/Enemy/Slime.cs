using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Slime : MonoBehaviour
{
    public float PatrolSpeed;
    public float startWaitTime;
    private float waitTime;

    public Transform movePos;
    public Transform LDPos;
    public Transform RUPos;
    public GameObject LeftMax;
    public GameObject RightMax;

    //追逐public
    public GameObject SlimeMovePos;
    public GameObject player;
    public float ChaseSpeed;
    public float distance;
    int dir = 1;

    //被攻擊時
    private bool ishurt = false; //是否受傷中
    private bool isattack = false; //是否攻擊中
    private bool isdie = false; //是否死亡

    //動畫控制
    private Animator animator;
    // Start is called before the first frame update
    void Start()
    {
        player = GameObject.Find("player");
        waitTime = startWaitTime;
        movePos.position = randomPos();
        animator = GetComponent<Animator>();
        animator.SetBool("Attack", false);
        animator.SetBool("Die",false);
    }

    // Update is called once per frame
    void Update()
    {
        distance = Vector2.Distance(transform.position, player.transform.position);
        Vector2 direction = player.transform.position - transform.position;
        if (ishurt == false && isattack == false && isdie == false)
        {
            //狀態判斷
            if (distance < 6 && player.transform.position.x <= RUPos.position.x && player.transform.position.x >= LDPos.position.x)
            {

                Vector2 cha = Vector2.MoveTowards(this.transform.position, player.transform.position, ChaseSpeed * Time.deltaTime);
                transform.position = new Vector3(cha.x, this.transform.position.y, this.transform.position.z);
                if (player.transform.position.x < transform.position.x)
                {
                    dir = -1;
                    transform.localScale = new Vector3(dir, 1, 1);
                }
                else
                {
                    dir = 1;
                    transform.localScale = new Vector3(dir, 1, 1);
                }

                if (distance < 3)
                {
                    animator.SetBool("Attack", true);
                }
                else
                {
                    animator.SetBool("Attack", false);
                }
            }
            else
            {
                patrol();
            }
        }
        //擊退效果
        if (ishurt)
        {
            GetComponent<SpriteRenderer>().color = new Color32(0, 45, 255, 255);
            Vector2 hurtmove = Vector2.MoveTowards(this.transform.position,new Vector2(this.transform.position.x + 1,this.transform.position.y), 10 * Time.deltaTime);
            Vector2 hurtmove2 = Vector2.MoveTowards(this.transform.position, new Vector2(this.transform.position.x - 1, this.transform.position.y), 10 * Time.deltaTime);
            if (player.transform.position.x < transform.position.x)
            {
                transform.position = new Vector3(hurtmove.x, this.transform.position.y, this.transform.position.z);
                Invoke("ishurtfalse", 0.2f);
            }
            else
            {
                transform.position = new Vector3(hurtmove2.x, this.transform.position.y, this.transform.position.z);
                Invoke("ishurtfalse", 0.2f);
            }
        }
        if (GetComponent<EnemyValue>().Enemyhealth <= 0)
        {
            isdie = true;
            Invoke("Die", 0.2f);
        }
    }
    void patrol()
    {
        animator.SetBool("Attack", false);
        transform.position = Vector2.MoveTowards(transform.position, movePos.position, PatrolSpeed * Time.deltaTime);
        if (Vector2.Distance(transform.position, movePos.position) < 0.1f)
        {
            if (waitTime <= 0)
            {
                movePos.position = randomPos();
                waitTime = startWaitTime;
            }
            else
            {
                waitTime = startWaitTime;
            }
        }
        if (SlimeMovePos.transform.position.x < transform.position.x)
        {
            dir = -1;
            transform.localScale = new Vector3(dir, 1, 1);
        }
        else
        {
            dir = 1;
            transform.localScale = new Vector3(dir, 1, 1);
        }
    }
    Vector2 randomPos()
    {
        Vector2 ranPos = new Vector2(Random.Range(LDPos.position.x, RUPos.position.x), Random.Range(LDPos.position.y, RUPos.position.y));
        return ranPos;
    }
    void ishurtfalse()
    {
        GetComponent<SpriteRenderer>().color = new Color32(255, 255, 255,255);
        ishurt = false;
    }
    void isattackfalse()
    {
        isattack = false;
    }
    void Die()
    {
        transform.position = new Vector3(this.transform.position.x, this.transform.position.y, this.transform.position.z);
        GetComponent<Collider2D>().enabled = false;
        animator.SetBool("Die", true);
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.tag == "attackpos")
        {
            ishurt = true;        
        }
        if (collision.tag == "Player")
        {
            isattack = true;
            Invoke("isattackfalse", 0.5f);
        }
    }
}
