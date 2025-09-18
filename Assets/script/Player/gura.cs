using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class gura : MonoBehaviour
{
    //RB
    public Rigidbody2D theRB;
    //���D
    public float jumpForce;
    float jumpcount;
    //�����ܼ�
    float moveSpeed;
    float WalkSpeed = 8;
    float RunSpeed = 12;    
    //�P�w�a��
    public Transform groundCheckPoint;
    public LayerMask whatisGround;
    //�ʵe
    public Animator anim;
    //�P�w����B����
    bool isTouchingFront;
    public Transform frontChickPoint;
    bool wallSliding;
    public float wallSlidingSpeed;
    //�����
    bool wallJumping = false;
    float wallJumpcount;
    //����
    private float vertical;
    private float speed = 8f;

    //�Z��
    public GameObject Weapons; //��ӪZ����
    public GameObject Weapon1;
    public GameObject Weapon2;

    //�˳�
    public GameObject Equipment1;
    public GameObject Equipment2;

    //���A��
    private bool isGrounded; //�P�w�a��
    private bool isLadder; //�P�w��l
    private bool isClimbing; //�P�w�O�_���b����l
    public static bool canclimbing = true; //�O�_�i�H����l
    public static bool canmoving = true; //�O�_�i����
    public static bool canattacking = true; //�O�_�i����
    public static bool canjumping = true; //�O�_�i���D
    public static bool cheatmove = false; //�@�����ʼҦ�
    public static bool ishurt = false; //�O�_���ˤ�
    public static bool isdie = false; //�O�_���`

    //���a����
    private AudioSource audioSource;
    public AudioClip hitsound; //���˭���

    private void Start()
    {
        canjumping = true;
        canclimbing = true;
        canmoving = true;
        canattacking = true;
        cheatmove = false;
        ishurt = false;
        isdie = false;
        audioSource = GetComponent<AudioSource>();
    }  
    void Update()
    {
        //���a�w�q
        isGrounded = Physics2D.OverlapCircle(groundCheckPoint.position, 0.3f, whatisGround);
        //�K��w�q
        isTouchingFront = Physics2D.OverlapCircle(frontChickPoint.position,0.3f, whatisGround);
        
        //�a�����P�w
        if(isGrounded)
        {
            wallJumping = false;
            wallJumpcount = 1;
            jumpcount = 1;
        }

        //������P�w
        if (wallJumpcount >= 0 && wallJumping && isGrounded == false)
        {
            jumpcount = 1;
        }
        
        //���D
        if (Input.GetKeyDown(KeyCode.Space) && jumpcount > 0 && Time.timeScale == 1 && canjumping == true)
        {
            if (wallJumping)
            {
                wallJumpcount--;
            }
            theRB.linearVelocity = new Vector2(theRB.linearVelocity.x, jumpForce);
            jumpcount--;
        }
        //�D���˪��A��
        if (!ishurt)
        {
            //����
            float move = Input.GetAxisRaw("Horizontal");
            float cheat = Input.GetAxisRaw("Vertical");
            if (canmoving == false)
            {
                theRB.linearVelocity = new Vector2(0, theRB.linearVelocity.y);
            }
            if (canmoving == true && cheatmove == false)
            {
                theRB.gravityScale = 5;
                theRB.linearVelocity = new Vector2(move * moveSpeed, theRB.linearVelocity.y);
                //�b�]�P�w
                if (Input.GetKey(KeyCode.LeftShift))
                {
                    moveSpeed = RunSpeed;
                }
                else
                {
                    moveSpeed = WalkSpeed;
                }
            }
            //�@������+�L��
            if (Input.GetKeyDown(KeyCode.Y) && Input.GetKey(KeyCode.C) && cheatmove == false)
            {
                cheatmove = true;
            }
            if (Input.GetKeyDown(KeyCode.N) && Input.GetKey(KeyCode.C) && cheatmove == true)
            {
                GetComponent<Collider2D>().enabled = true;
                cheatmove = false;
            }
            if (cheatmove == true)
            {
                theRB.linearVelocity = new Vector2(move * moveSpeed, cheat * moveSpeed);
                GetComponent<Collider2D>().enabled = false;
                if (Input.GetKey(KeyCode.LeftShift))
                {
                    moveSpeed = RunSpeed;
                }
                else
                {
                    moveSpeed = WalkSpeed;
                }
            }
            //������V
            if (attackzone.attacking == false && ishurt == false)
            {
                if (theRB.linearVelocity.x > 0 && Time.timeScale == 1)
                {
                    transform.localScale = Vector3.one;
                }
                else if (theRB.linearVelocity.x < 0 && Time.timeScale == 1)
                {
                    transform.localScale = new Vector3(-1f, 1f, 1f);
                }
            }
            //�O�_����
            if (isTouchingFront && move != 0 && attackzone.attacking == false)
            {
                theRB.linearVelocity = new Vector2(0, theRB.linearVelocity.y);
            }
            if (isTouchingFront && move != 0 && isGrounded == false)
            {
                wallSliding = true;
            }
            else
            {
                canattacking = true;
                wallSliding = false;
            }
        }
              
        //����+�O�_�i����
        if (wallSliding)
        {
            canattacking = false;
            theRB.linearVelocity = new Vector2(theRB.linearVelocity.x, Mathf.Clamp(theRB.linearVelocity.y, wallSlidingSpeed, float.MaxValue));
            if (wallJumpcount > 0)
            {
                wallJumping = true;
            }
        }
        //�ʵe
        anim.SetFloat("speed", Mathf.Abs(theRB.linearVelocity.x));
        anim.SetBool("isGrounded", isGrounded);
        anim.SetBool("Onladder", isClimbing);
        //���`
        if (isdie)
        {
            Weapons.SetActive(false);
            theRB.constraints = RigidbodyConstraints2D.FreezeAll;
            anim.SetBool("Die", true);
        }

        //����
        if (canclimbing && isLadder)
        {
            vertical = Input.GetAxis("Vertical");
            if (Mathf.Abs(vertical) > 0f)
            {
                isClimbing = true;
            }
        }
        else
        {
            vertical = 0;
        }

        //�������Z���@
        if (Input.GetKeyDown(KeyCode.Alpha1) && Time.timeScale == 1 && isClimbing == false)
        {
            Weapon1.SetActive(true);
            Weapon2.SetActive(false);
        } 
        //�������Z���G
        if (Input.GetKeyDown(KeyCode.Alpha2) && Time.timeScale == 1 && Weapon2.transform.GetChild(0).GetComponent<EquipmentPower>() != null && isClimbing == false)
        {
            Weapon1.SetActive(false);
            Weapon2.SetActive(true);
        }
        //�������Z���@�����O
        if (Weapon1.activeInHierarchy)
        {
            if (Weapon1.transform.GetChild(0).GetComponent<EquipmentPower>() == null)
            {
                HealthController.weaponAtk = 0;
            }
            else
            { 
            HealthController.weaponAtk = Weapon1.transform.GetChild(0).GetComponent<EquipmentPower>().Attack;
            }      
        }
        //�������Z���G�����O
        if (Weapon2.activeInHierarchy)
        {
            if (Weapon2.transform.GetChild(0).GetComponent<EquipmentPower>() == null)
            {
                HealthController.weaponAtk = 0;
            }
            else
            {
                HealthController.weaponAtk = Weapon2.transform.GetChild(0).GetComponent<EquipmentPower>().Attack;
            }
        }
        //�˳Ƨ����O�[��
        if (Equipment1.transform.GetChild(0).GetComponent<EquipmentPower>() != null && Equipment2.transform.GetChild(0).GetComponent<EquipmentPower>() == null)
        {
            HealthController.BuffATK = Equipment1.transform.GetChild(0).GetComponent<EquipmentPower>().Attack;
            HealthController.BuffHP = Equipment1.transform.GetChild(0).GetComponent<EquipmentPower>().HP;
        }
        else if (Equipment1.transform.GetChild(0).GetComponent<EquipmentPower>() == null && Equipment2.transform.GetChild(0).GetComponent<EquipmentPower>() != null)
        {
            HealthController.BuffATK = Equipment2.transform.GetChild(0).GetComponent<EquipmentPower>().Attack;
            HealthController.BuffHP = Equipment2.transform.GetChild(0).GetComponent<EquipmentPower>().HP;
        }
        else if (Equipment1.transform.GetChild(0).GetComponent<EquipmentPower>() != null && Equipment2.transform.GetChild(0).GetComponent<EquipmentPower>() != null)
        {
            HealthController.BuffATK = (Equipment1.transform.GetChild(0).GetComponent<EquipmentPower>().Attack + Equipment2.transform.GetChild(0).GetComponent<EquipmentPower>().Attack);
            HealthController.BuffHP = (Equipment1.transform.GetChild(0).GetComponent<EquipmentPower>().HP + Equipment2.transform.GetChild(0).GetComponent<EquipmentPower>().HP);
        }
        else
        {
            return;
        }
    }
    private void FixedUpdate()
    {
        if (isClimbing)
        {
            if (theRB.linearVelocity.x == 0f && theRB.linearVelocity.y == 0f && !isdie)
            {
                anim.speed = 0;
            }
            else
            {
                anim.speed = 1f;
            }
            jumpcount = 1;
            canattacking = false;
            Weapons.SetActive(false);
            theRB.gravityScale = 0f;
            theRB.linearVelocity = new Vector2(theRB.linearVelocity.x , vertical * speed);           
        }
        else
        {
            anim.speed = 1f;
            Weapons.SetActive(true);
            theRB.gravityScale = 5f;
        }
    }
    private void OnTriggerEnter2D(Collider2D other)
    {
        //�I�즺�`��
        if (other.gameObject.tag == "deadzone")
        {
            HealthController.currentHealth = HealthController.currentHealth - 9999;
        }
        //�I�쳴��(�I��|�u�_��(�a����))
        if (other.gameObject.tag == "danger")
        {
            transform.GetChild(0).GetComponent<SpriteRenderer>().color = new Color32(255, 45, 0,255);
            audioSource.clip = hitsound;
            audioSource.Play();
            HealthController.currentHealth = HealthController.currentHealth - 100;
            wallJumping = false;
            wallJumpcount = 1;
            jumpcount = 1;
            theRB.linearVelocity = new Vector2(theRB.linearVelocity.x, jumpForce * 1.5f);
            Invoke("Hurtcolorfalse", 0.2f);
        }
        //�I�쳴��(����|�V�k�u(���W��))
        if (other.gameObject.tag == "danger2")
        {
            ishurt = true;
            transform.GetChild(0).GetComponent<SpriteRenderer>().color = new Color32(255, 45, 0, 255);
            audioSource.clip = hitsound;
            audioSource.Play();
            HealthController.currentHealth = HealthController.currentHealth - 100;
            wallJumping = false;
            wallJumpcount = 1;
            jumpcount = 1;
            theRB.linearVelocity = new Vector2(theRB.linearVelocity.x + 8, theRB.linearVelocity.y);
            Invoke("Hurtfalse", 0.2f);
            Invoke("Hurtcolorfalse", 0.2f);
        }
        //�I��ĤH(�Q���h)
        if (other.gameObject.tag == "enemy")
        {
            ishurt = true;
            transform.GetChild(0).GetComponent<SpriteRenderer>().color = new Color32(255, 45, 0, 255);
            audioSource.clip = hitsound;
            audioSource.Play();
            theRB.linearVelocity = new Vector2(0, theRB.linearVelocity.y);
            isLadder = false;
            isClimbing = false;
            canattacking = true;
            wallJumping = false;
            wallJumpcount = 1;
            jumpcount = 1;
            if (transform.position.x < other.transform.position.x)
            {
                theRB.linearVelocity = new Vector2(theRB.linearVelocity.x - 8, theRB.linearVelocity.y);
                if (isGrounded == false)
                {
                    theRB.linearVelocity = new Vector2(theRB.linearVelocity.x,jumpForce);
                }
                Invoke("Hurtfalse", 0.2f);
                Invoke("Hurtcolorfalse", 0.2f);
            }
            else if (transform.position.x > other.transform.position.x)
            {
                theRB.linearVelocity = new Vector2(theRB.linearVelocity.x + 8, theRB.linearVelocity.y);
                if (isGrounded == false)
                {
                    theRB.linearVelocity = new Vector2(theRB.linearVelocity.x, jumpForce);
                }
                Invoke("Hurtfalse", 0.2f);
                Invoke("Hurtcolorfalse", 0.2f);
            }

        }
    }    

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.gameObject.tag == "Ladder")
        {
            isLadder = false;
            isClimbing = false;
            canattacking = true;
        }
    }
    private void OnTriggerStay2D(Collider2D other)
    {
        //��l
        if (other.gameObject.tag == "Ladder")
        {      
         isLadder = true;
        }
    }
    void Hurtfalse()
    {
        ishurt = false;
    }
    void Hurtcolorfalse()
    {
        transform.GetChild(0).GetComponent<SpriteRenderer>().color = new Color32(255, 255, 255,255);
        canclimbing = true;
    }
}

