using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerHuman : MonoBehaviour
{ 
    [SerializeField] Animator animator;

    public IEnumerator StartAnimation()
    {
        animator.SetBool("isPull", true);
        yield return new WaitForSeconds(0.75f);
        animator.SetBool("isPull", false);
        animator.speed = 0;
    }

    public void RestartAnimation()
    {
        animator.speed = 1;
    }
}
