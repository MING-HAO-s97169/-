using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BackgroundParallax : MonoBehaviour
{
    [SerializeField] private Vector2 parallaxeffect;
    private Transform cam;
    private Vector3 lastcampos;
    private float textureunitsizeX;
    private Sprite sprite;
    private Texture2D texture;
    // Start is called before the first frame update
    void Start()
    {
        cam = Camera.main.transform;
        lastcampos = cam.position;
        sprite = GetComponent<SpriteRenderer>().sprite;
        texture = sprite.texture;
        textureunitsizeX = texture.width / sprite.pixelsPerUnit;
    }
    // Update is called once per frame
    void LateUpdate()
    {
        Vector3 deltaMovement = cam.position - lastcampos;
        transform.position += new Vector3(deltaMovement.x * parallaxeffect.x,0);
        lastcampos = cam.position;
        if (Mathf.Abs(cam.position.x - transform.position.x ) >= textureunitsizeX)
        {
            float offsetpositionX = (cam.position.x - transform.position.x) % textureunitsizeX;
            transform.position = new Vector3(cam.position.x + offsetpositionX, transform.position.y,transform.position.z);
        }
    }
}
