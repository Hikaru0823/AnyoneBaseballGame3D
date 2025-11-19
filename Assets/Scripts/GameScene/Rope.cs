using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Rope : MonoBehaviour
{
    Vector3 initPos;
    Vector3 initRot;
    Vector3 pullPos = new Vector3(-110f, 5.54f, -9.76f);
    Rigidbody rb;

    void Start()
    {
        initPos = transform.localPosition;
        initRot = transform.localRotation.eulerAngles;
        rb = GetComponent<Rigidbody>();
    }

    public void Pull()
    {
        transform.DOLocalMove(pullPos, 0.5f).SetEase(Ease.Linear).OnComplete(() =>
        {
            rb.useGravity = true;
            rb.constraints = RigidbodyConstraints.None;
        });
    }

    public void Return()
    {
        rb.useGravity = false;
        rb.constraints = RigidbodyConstraints.FreezeAll;
        transform.DOLocalRotate(initRot, 0.3f).SetEase(Ease.Linear);
        transform.DOLocalMove(pullPos, 0.3f).SetEase(Ease.Linear).OnComplete(() =>
        {
            transform.DOLocalMove(initPos, 0.45f).SetEase(Ease.Linear);
        });
    }
}
