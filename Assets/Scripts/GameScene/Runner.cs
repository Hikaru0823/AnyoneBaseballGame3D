using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;

public class Runner : MonoBehaviour
{
    Vector3[] runnerPos = new Vector3[4]
    {
        new Vector3(-2, 0, 0),
        new Vector3(46, 0, -48),
        new Vector3(94, 0, 0),
        new Vector3(46, 0, 48),
    };

    Quaternion[] runnerRot = new Quaternion[4]
    {
        Quaternion.Euler(new Vector3(0, 225, 0)),
        Quaternion.Euler(new Vector3(0, 135, 0)),
        Quaternion.Euler(new Vector3(0, 45, 0)),
        Quaternion.Euler(new Vector3(0, -45, 0)),
    };

    int _points = 0;
    int prePoints = 0;


    void Start()
    {
        transform.position = runnerPos[0];
        transform.rotation = runnerRot[0];
    }

    public void StartRun(int points)
    {
        _points += points;

        if (prePoints > 0)
        {
            switch (prePoints)
            {
                case 1:
                    FirstToSecond();
                    break;
                case 2:
                    SecondToThird();
                    break;
                case 3:
                    ThirdToHome();
                    break;
            }
        }
        else
        {
            HomeToFirst();
        }

        prePoints = _points;
    }

    private void HomeToFirst()
    {
        transform.position = runnerPos[0];
        transform.rotation = runnerRot[0];

        transform.DOMove(runnerPos[1], 1f).SetEase(Ease.InOutQuint)
        .OnComplete(() =>
        {
            transform.rotation = runnerRot[1];
            if (_points == 1)
                return;
            FirstToSecond();
        });
    }

    private void FirstToSecond()
    { 
        transform.DOMove(runnerPos[2], 1f).SetEase(Ease.InOutQuint)
        .OnComplete(() =>
        {
            transform.rotation = runnerRot[2];
            if (_points == 2)
                return;
            SecondToThird();
        });
    }
    private void SecondToThird()
    {
        transform.DOMove(runnerPos[3], 1f).SetEase(Ease.InOutQuint)
        .OnComplete(() =>
        {
            transform.rotation = runnerRot[3];
            if (_points == 3)
                return;
            ThirdToHome();
        });
    }

    private void ThirdToHome()
    {
        transform.DOMove(runnerPos[0], 1f).SetEase(Ease.InOutQuint)
        .OnComplete(() =>
        {
            transform.DOMove(new Vector3(-35, 0, -33), 3f).SetEase(Ease.Linear)
            .OnComplete(() =>
            {
                Destroy(gameObject);
            });
        });
    }
}
