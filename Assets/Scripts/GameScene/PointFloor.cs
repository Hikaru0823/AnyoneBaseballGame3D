using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PointFloor : MonoBehaviour
{
    [SerializeField] public int thisPoint = 0;

    ScoreDirector scoreDirector;
    void Start()
    {
        scoreDirector = GameObject.Find("ScoreDirector").GetComponent<ScoreDirector>();
    }

    public void AddCount()
    {
        switch(thisPoint)
        {
            case 0:
                scoreDirector.SetScore(ScoreDirector.Judge.Out);
                break;
            case 1:
                scoreDirector.SetScore(ScoreDirector.Judge.Hit);
                break;
            case 2:
                scoreDirector.SetScore(ScoreDirector.Judge.TwoBH);
                break;
            case 3:
                scoreDirector.SetScore(ScoreDirector.Judge.ThreeBH);
                break;
            case 4:
                scoreDirector.SetScore(ScoreDirector.Judge.HomeRun);
                break;
        }
    }
}
