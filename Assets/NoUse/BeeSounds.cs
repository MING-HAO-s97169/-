using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class BeeSounds : MonoBehaviour
{
    public AudioClip beesound;
    private AudioSource beeaudioSource;

    private void Start()
    {
        beeaudioSource = GetComponent<AudioSource>();
    }
    private void Update()
    {
        beeaudioSource.clip = beesound;
        if (Time.timeScale == 0)
        {
            beeaudioSource.Pause();
        }
        if (Time.timeScale == 1)
        {
            beeaudioSource.UnPause();
        }
    }
    // Start is called before the first frame update
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.tag == "Player")
        {
            beeaudioSource.Play();
        }
    }
    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.gameObject.tag == "Player")
        {
            beeaudioSource.Stop();
        }

    }
}
