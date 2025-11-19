using ScriptableEvent;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using KanKikuchi.AudioManager;

public class Firework : MonoBehaviour
{
    public GameEvent resetBallEvent;
    // Start is called before the first frame update
    float delayTime;
    void OnEnable()
    {
        delayTime = this.GetComponent<ParticleSystem>().main.startDelayMultiplier;
        StartCoroutine(PlaySE());
    }

    // Update is called once per frame
    IEnumerator PlaySE()
    {
        yield return new WaitForSeconds(delayTime + 0.5f);
        SEManager.Instance.Play(SEPath.FIREWORK);
        SEManager.Instance.Play(SEPath.HIT_BALL);
    }

    //public void OnResetball()
    //{
    //    StopCoroutine(PlaySE());
    //    this.GetComponent<ParticleSystem>().Stop();
    //}
}
