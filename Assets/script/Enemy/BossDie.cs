using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BossDie : MonoBehaviour
{
    public static bool bossdie;
    private Animator animator;
    private void Start()
    {
        bossdie = false;
        animator = GetComponent<Animator>();
        animator.SetBool("Die", bossdie);
    }
    private void Update()
    {
        animator.SetBool("Die", bossdie);
    }
}
