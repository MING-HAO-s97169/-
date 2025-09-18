using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ItemTime : MonoBehaviour
{
    private SpriteRenderer sprite;
    public float Timer = 20;
    // Start is called before the first frame update
    void Start()
    {
        Timer = 20;
        sprite = GetComponent<SpriteRenderer>();
    }

    // Update is called once per frame
    void Update()
    {
        Timer -= Time.deltaTime;
        if (Timer <= 5)
        {
            sprite.color = new Color(255f/255f, 255f / 255f, 255f / 255f, 100f / 255f);
        }
        if (Timer <= 0)
        {
            Destroy(gameObject);
        }
    }
}
