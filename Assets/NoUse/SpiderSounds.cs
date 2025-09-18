using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SpiderSounds : MonoBehaviour
{
    public AudioClip spidersound;
    private AudioSource spideraudioSource;

    private void Start()
    {
        spideraudioSource = GetComponent<AudioSource>();
    }
    private void Update()
    {
        spideraudioSource.clip = spidersound;
        if (Time.timeScale == 0)
        {
            spideraudioSource.Pause();
        }
        if (Time.timeScale == 1)
        {
            spideraudioSource.UnPause();
        }
    }
    // Start is called before the first frame update
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.tag == "Player")
        {
         spideraudioSource.Play();
        }
    }
    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.gameObject.tag == "Player")
        {
             spideraudioSource.Stop();
        }

    }
}
