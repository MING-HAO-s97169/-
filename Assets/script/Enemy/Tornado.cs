using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Tornado : MonoBehaviour
{
    public float speed;
    public float startWaitTime;
    private float waitTime;

    public Transform movePos;
    public Transform LDPos;
    public Transform RUPos;
    // Start is called before the first frame update
    void Start()
    {
        waitTime = startWaitTime;
        movePos.position = randomPos();
    }

    // Update is called once per frame
    void Update()
    {
        transform.position = Vector2.MoveTowards(transform.position, movePos.position, speed * Time.deltaTime);
        if (Vector2.Distance(transform.position, movePos.position) < 0.1f)
        {
            movePos.position = randomPos();
            /*if (waitTime <= 0)
            {
              waitTime = 0;
            }
            else
            {
              waitTime = startWaitTime;
            }*/
        }

    }
    Vector2 randomPos()
    {
        Vector2 ranPos = new Vector2(Random.Range(LDPos.position.x, RUPos.position.x), Random.Range(LDPos.position.y, RUPos.position.y));
        return ranPos;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.tag == "Player")
        {
            gura.ishurt = true;
        }
    }
}