using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BackMusic : MonoBehaviour
{
    //­I´º­µ¼Ö
    public AudioClip backsound;
    private AudioSource backaudioSource;
    // Start is called before the first frame update
    void Start()
    {
        backaudioSource = GetComponent<AudioSource>();
        backaudioSource.clip = backsound;
        backaudioSource.Play();
    }

    // Update is called once per frame
    void Update()
    {
        
        if (Time.timeScale == 0)
        {
            backaudioSource.Pause();
        }
        if (Time.timeScale == 1)
        {
            backaudioSource.UnPause();
        }
    }
}
