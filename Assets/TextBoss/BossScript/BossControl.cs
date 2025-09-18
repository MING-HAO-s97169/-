using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class BossControl : MonoBehaviour
{
    int lastState;
    int state;
    //State CD
    float stateCD;
    float TeleportCD;
    float fireBallCD;
    float ChargeCD;
    float chargeReady;
    float chargeEnd;
    //Animator
    private Animator witch;
    //轉向public
    public GameObject Face;
    int dir;
    //傳送位置
    public Transform TPPosLeftUp;
    public Transform TPPosLeftDown;
    public Transform TPPosRightUp;
    public Transform TPPosRightDown;
    public float moveSpeed;
    //充能攻擊位置
    public Transform gressWheelPos;
    //進入結局黑畫面
    public GameObject EndBlack;
    private int EndTime;
    //FireBall
    [SerializeField]
    public GameObject FireballPrefab;
    public GameObject gressWheelPrefab;
    void Start()
    {
        EndTime = 0;
        EndBlack.GetComponent<Image>().color = new Color(0, 0, 0, 0);

        witch = GetComponent<Animator>();
        stateCD = 2f;
        state = Random.Range(0, 4);
        lastState = state;
    }
    void Update()
    {
        //狀態機
        if (stateCD <= 0)
        {
            state = Random.Range(0, 4);
            if (state == lastState)
            {
                state = Random.Range(0, 4);
            }            
            switch (state)
            {
                case 0:
                {
                        TeleportMode();
                        FireSkill();
                        Debug.Log("1");
                        break;
                }
                case 1:
                {
                        ChargeAttack();
                        Debug.Log("2");
                        break;
                }
                case 2:
                    {
                        TeleportMode();
                        FireSkill();
                        Debug.Log("3");
                        break;
                    }
                case 3:
                    {
                        TeleportMode();
                        FireSkill();
                        Debug.Log("4");
                        break;
                    }
            }
            stateCD = 4;
            lastState = state;
        }
        //計時
        stateCD -= Time.deltaTime;
        //CD Cold Down
        TeleportCD -= Time.deltaTime;
        fireBallCD -= Time.deltaTime;
        ChargeCD -= Time.deltaTime;
        chargeReady -= Time.deltaTime;
        chargeEnd -= Time.deltaTime;
        //轉向
        if (Face.transform.position.x>this.transform.position.x)
        {
            dir = 1;
            transform.localScale = new Vector3(dir, 1, 1);
        }
        else
        {
            dir = -1;
            transform.localScale = new Vector3(dir, 1, 1);
        }

        //王戰死
        if (GetComponent<EnemyValue>().Enemyhealth <= 0)
        {

            EndBlack.GetComponent<Image>().color = Color.Lerp(EndBlack.GetComponent<Image>().color, Color.black, 5 * Time.deltaTime);
            if (EndBlack.GetComponent<Image>().color.a > 0.95f)
            {
                SceneManager.LoadScene(10);
            }
        }
    }
    //各個狀態機
    void TeleportMode()
    {
        if (TeleportCD <= 0)
        {
            int tpPos = Random.Range(0, 4);
            switch (tpPos)
            {
                case 0:
                    {
                        transform.position = TPPosLeftUp.transform.position;
                        witch.SetBool("charge", false);
                        TeleportCD += 6;
                        if (TPPosLeftUp.transform.position.x < transform.position.x)
                        {
                            dir = -1;
                            transform.localScale = new Vector3(dir, 1, 1);
                        }
                        else
                        {
                            dir = 1;
                            transform.localScale = new Vector3(dir, 1, 1);
                        }
                        break;
                    }
                case 1:
                    {
                        transform.position = TPPosLeftDown.transform.position;
                        witch.SetBool("charge", false);
                        TeleportCD += 6;
                        if (TPPosLeftDown.transform.position.x < transform.position.x)
                        {
                            dir = -1;
                            transform.localScale = new Vector3(dir, 1, 1);
                        }
                        else
                        {
                            dir = 1;
                            transform.localScale = new Vector3(dir, 1, 1);
                        }
                        break;
                    }
                case 2:
                    {
                        transform.position = TPPosRightUp.transform.position;
                        witch.SetBool("charge", false);
                        TeleportCD += 6;
                        if (TPPosRightUp.transform.position.x < transform.position.x)
                        {
                            dir = -1;
                            transform.localScale = new Vector3(dir, 1, 1);
                        }
                        else
                        {
                            dir = 1;
                            transform.localScale = new Vector3(dir, 1, 1);
                        }
                        break;
                    }
                case 3:
                    {
                        transform.position = TPPosRightDown.transform.position;
                        witch.SetBool("charge", false);
                        TeleportCD += 6;
                        if (TPPosRightDown.transform.position.x < transform.position.x)
                        {
                            dir = -1;
                            transform.localScale = new Vector3(dir, 1, 1);
                        }
                        else
                        {
                            dir = 1;
                            transform.localScale = new Vector3(dir, 1, 1);
                        }
                        break;
                    }
            }
        }
    }
    public void Cyclone()
    {

    }
    public void FireSkill()
    {
        if (fireBallCD <= 0)
        {
            int d = 20;
            float d_angle = 360 / d;
            float d_radian = 360 / d * Mathf.PI / 180;

            for (int i = 0; i < d; i++)
            {
                GameObject Fire = Instantiate(FireballPrefab, this.transform.position, Quaternion.identity);
                FireBall b = Fire.GetComponent<FireBall>();
                b.radian = d_radian * i;
            }
            fireBallCD += 2;
        }
    }
    void ChargeAttack() 
    {        
        if (ChargeCD <= 0)
        {
            transform.position = gressWheelPos.transform.position;
            witch.SetBool("charge", true);
            int c = 6;
            float c_angle = 360 / c;
            float c_radian = 360 / c * Mathf.PI / 180;

            for (int i = 0; i < c; i++)
            {
                GameObject gressWheel = Instantiate(gressWheelPrefab, this.transform.position, Quaternion.identity);
                gressWheel b = gressWheel.GetComponent<gressWheel>();
                b.radian = c_radian * i;
                chargeEnd = 2f;
            }
            ChargeCD += 4;           
        }        
    }
    void BeHit()
    {
        GetComponent<SpriteRenderer>().color = new Color32(255, 45, 0, 255);
        Invoke("ishurtfalse", 0.2f);
    }
    void ishurtfalse()
    {
        GetComponent<SpriteRenderer>().color = new Color32(255, 255, 255, 255);
    }
    void Death()
    {

    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.tag == "attackpos")
        {
            BeHit();
        }
    }
}
