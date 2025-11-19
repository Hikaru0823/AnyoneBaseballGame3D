using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CountBoard : MonoBehaviour
{
    [SerializeField] private GameObject _ballImagePrefab;
    [SerializeField] private GameObject _strikeImagePrefab;
    [SerializeField] private GameObject _outImagePrefab;
    [SerializeField] private Transform _ballContent;
    [SerializeField] private Transform _strikeContent;
    [SerializeField] private Transform _outContent;

    public int ballCount = 0;
    public int strikeCount = 0;
    public int outCount = 0;

    public void Ball()
    {
        ballCount++;
        Instantiate(_ballImagePrefab, _ballContent);
    }

    public void Strike()
    {
        strikeCount++;
        Instantiate (_strikeImagePrefab, _strikeContent);
    }

    public void Out()
    {
        outCount++;
        ResetBallCount();
        ResetStrikeCount();
        Instantiate(_outImagePrefab, _outContent);
    }

    public void Faul()
    {
        if (strikeCount > 1)
            return;
        Strike();
    }

    public void OnPointAdded()
    {
        ResetBallCount();
        ResetStrikeCount();
    }

    public void ResetBallCount()
    {
        ballCount = 0;
        foreach (Transform child in _ballContent)
        {
            Destroy(child.gameObject);
        }
    }

    public void ResetStrikeCount()
    {
        strikeCount = 0;
        foreach (Transform child in _strikeContent)
        {
            Destroy(child.gameObject);
        }
    }

    public void ResetOutCount()
    {
        outCount = 0;
        foreach (Transform child in _outContent)
        {
            Destroy(child.gameObject);
        }
    }

    public void ResetAll()
    {
        ResetOutCount();
        ResetBallCount();
        ResetStrikeCount();
    }

    public bool ConfirmStatus(out ScoreDirector.Judge judge)
    {
        if(ballCount>3)
        { 
            judge = ScoreDirector.Judge.FourBall;
            return true;
        }
        if(strikeCount>2)
        {
            judge = ScoreDirector.Judge.Out;
            return true;
        }
        if(outCount > 2)
        {
            ResetOutCount();
        }

        judge = default;
        return false;
    }
}
