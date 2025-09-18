using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TimeTrap : MonoBehaviour
{
    public GameObject Trap1; //³´¨À
    public float Time; //¶¡¹j®É¶¡
    // Start is called before the first frame update
    void Start()
    {
        InvokeRepeating(nameof(RepeatTrap), Time, Time);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    void RepeatTrap()
    {
        StartCoroutine(TrapWaitTime());
    }
    IEnumerator TrapWaitTime()
    {
        if (!Trap1.activeInHierarchy)
        {
            Trap1.SetActive(true);
        }
        else
        {
            Trap1.SetActive(false);
        }
        yield return new WaitForSeconds(0);
    }
}
