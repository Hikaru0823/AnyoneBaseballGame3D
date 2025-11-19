using DG.Tweening;
using System;
using ScriptableEvent;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SocialPlatforms.Impl;
using UnityEngine.UI;
using System.Linq;
using KanKikuchi.AudioManager;
using Unity.VisualScripting;

public class ScoreDirector : MonoBehaviour
{
    public enum Judge
    {
        Out, Faul, Hit, TwoBH, ThreeBH, HomeRun, Ball, Strike, FourBall
    };

    private Dictionary<Judge, int> _pointByJudge = new Dictionary<Judge, int>()
    {
        [Judge.Out] = 0,
        [Judge.Faul] = 0,
        [Judge.Hit] = 1,
        [Judge.TwoBH] = 2,
        [Judge.ThreeBH] = 3,
        [Judge.HomeRun] = 4,
        [Judge.Ball] = 0,
        [Judge.Strike] = 0,
        [Judge.FourBall] = 1,
    };

    [SerializeField] private Canvas scoreCanvas;
    [SerializeField] private DataScriptable data;
    [SerializeField] private TMP_Text _judgeText;

    [SerializeField] private TMP_Text totalPointText;
    [SerializeField] private GameObject addPointPanelPrefab;
    [SerializeField] private Transform evaluationContent;
    [SerializeField] private GameObject evaluationChildPrefab;
    [SerializeField] private GameObject[] unitEvaliationPrefabs;

    [SerializeField] private GameObject fireWorks;
    [SerializeField] private GameObject runnerPrefab;
    [SerializeField] private CountBoard _countBoard;

    [SerializeField] private Transform[] pointContents;
    [SerializeField] private GameObject[] teamPrefabs;
    [SerializeField] private TextMeshProUGUI pointTextsPrefab;
    [SerializeField] private TextMeshProUGUI frequenceText;

    bool isPoint;
    bool isIn = true;

    GameObject evaluationChild;
    int totalWhiteScore = 0;
    int totalRedScore = 0;
    int totalWhiteScoreOnce = 0;
    int totalRedScoreOnce = 0;

    int frequenceCount = 1;
    string evaluation;
    Color[] colors = new Color[5] {Color.red, Color.white, Color.blue, Color.blue, Color.yellow};
    List<float> points = new();
    List<float> _buttonClickTime = new();
    List<float> _buttonClickOutTime = new();
    List<float> _startTime = new();

    TextMeshProUGUI[] teamTexts = new TextMeshProUGUI[2];
    TextMeshProUGUI[] pointTexts = new TextMeshProUGUI[2];

    GameManager gameManager;
    NetworkGameManager networkGameManager;
    UIManager uiManager;

    private void Start()
    {
        scoreCanvas.enabled = false;
        gameManager = GameObject.FindObjectOfType<GameManager>();
        uiManager = GameObject.FindObjectOfType<UIManager>();
        if(data.mode == DataScriptable.Mode.Network)
        {
            frequenceText.text = "1‰ñ•\";
            networkGameManager = FindObjectOfType<NetworkGameManager>(); 
        }
    }

    public void GameStartUI()
    {
        switch (data.mode)
        {
            case DataScriptable.Mode.TwoPlayer:
                SetPointPanel(2);
                break;
            case DataScriptable.Mode.Network:
                SetPointPanel(2);
                break;
            default:
                SetPointPanel(1);
                break;
        }
    }

    public void SetPointPanel(int num)
    {
        scoreCanvas.enabled = true;
        for (int i = 0; i < num; i++)
        {
            teamTexts[i] = Instantiate(teamPrefabs[i], pointContents[0]).GetComponentInChildren<TextMeshProUGUI>();
            pointTexts[i] = Instantiate(pointTextsPrefab, pointContents[1]);
        }

        if (num == 1)
        { 
            //teamTexts[0].text = data.MyPlayerName[0].ToString();
            teamTexts[0].text = "”’";
            Instantiate(unitEvaliationPrefabs[0], evaluationContent);
        }
        else
        {
            Instantiate(unitEvaliationPrefabs[1], evaluationContent);           
            evaluationChild = Instantiate(evaluationChildPrefab, evaluationContent);
            evaluationChild.transform.GetChild(3).GetComponent<TextMeshProUGUI>().text = frequenceCount.ToString();
        }
    }

    public void ChangeFrequence()
    {
        if (data.mode == DataScriptable.Mode.Network || data.mode == DataScriptable.Mode.TwoPlayer)
        {
            if (_countBoard.outCount == 3 && data.mode == DataScriptable.Mode.TwoPlayer)
            {
                if (isIn)
                    uiManager.SetChangePanel("White", "Red", teamPrefabs[0].GetComponent<Image>().mainTexture, teamPrefabs[1].GetComponent<Image>().mainTexture);
                else
                    uiManager.SetChangePanel("Red", "White", teamPrefabs[1].GetComponent<Image>().mainTexture, teamPrefabs[0].GetComponent<Image>().mainTexture);
            }

            isIn = !isIn;
            _countBoard.ResetAll();
            if (isIn)
            {
                frequenceCount++;
                evaluationChild = Instantiate(evaluationChildPrefab, evaluationContent);
                evaluationChild.transform.GetChild(3).GetComponent<TextMeshProUGUI>().text = frequenceCount.ToString();
                totalRedScoreOnce = 0;
                totalWhiteScoreOnce = 0;
                frequenceText.text = frequenceCount.ToString() + "‰ñ•\";
            }
            else
            {
                frequenceText.text = frequenceCount.ToString() + "‰ñ— ";
            }
        }
    }

    public void ChangeTeamPoint(int _point, PlayerRegister.TeamName team = PlayerRegister.TeamName.White)
    {
        switch (team)
        {
            case PlayerRegister.TeamName.White:
                totalWhiteScore += _point;
                totalWhiteScoreOnce += _point;
                pointTexts[0].text = totalWhiteScore.ToString();
                if (data.mode == DataScriptable.Mode.Network)
                    evaluationChild.transform.GetChild(4).GetComponent<TextMeshProUGUI>().text = totalWhiteScoreOnce.ToString();
                break;
            case PlayerRegister.TeamName.Red:
                totalRedScore += _point;
                totalRedScoreOnce += _point;
                pointTexts[1].text = totalRedScore.ToString();
                evaluationChild.transform.GetChild(5).GetComponent<TextMeshProUGUI>().text = totalRedScoreOnce.ToString();
                break;

        }
    }

    public void SetScore(Judge judge)
    {
        var isHit = false;
        switch(judge)
        {
            case Judge.Out:
                _countBoard.Out();
                if (data.mode == DataScriptable.Mode.TwoPlayer)
                    gameManager.OnOutButter(_countBoard.outCount);
                _judgeText.text = judge.ToString() + "!";
                evaluation = "Out";
                SEManager.Instance.Play(SEPath.OGI_OUT);
                isPoint = false;
                isHit = true;
                break;
            case Judge.Faul:
                _countBoard.Faul();
                _judgeText.text = judge.ToString() + "!";
                evaluation = "F";
                SEManager.Instance.Play(SEPath.OGI_FAUL);
                isPoint = false;
                isHit = true;
                break;
            case Judge.Hit:
                _countBoard.OnPointAdded();
                _judgeText.text = judge.ToString() + "!";
                evaluation = "Hit";
                SEManager.Instance.Play(SEPath.OGI_HIT);
                isPoint = true;
                isHit = true;
                break;
            case Judge.TwoBH:
                _countBoard.OnPointAdded();
                _judgeText.text = judge.ToString() + "!";
                evaluation = "2BH";
                SEManager.Instance.Play(SEPath.OGI_2BH);
                isPoint = true;
                isHit = true;
                break;
            case Judge.ThreeBH:
                _countBoard.OnPointAdded();
                _judgeText.text = judge.ToString() + "!";
                evaluation = "3BH";
                SEManager.Instance.Play(SEPath.OGI_3BH);
                isPoint = true;
                isHit = true;
                break;
            case Judge.HomeRun:
                _countBoard.OnPointAdded();
                _judgeText.text = judge.ToString() + "!";
                evaluation = "HR";
                SEManager.Instance.Play(SEPath.OGI_HOMERUN);
                SEManager.Instance.Play(SEPath.BASEBALL_CHEER4);
                StartCoroutine(SetFireWorks());
                isPoint = true;
                isHit = true;
                break;
            case Judge.Ball:
                _countBoard.Ball();
                _judgeText.text = judge.ToString() + "!";
                evaluation = "B";
                SEManager.Instance.Play(SEPath.OGI_BALL);
                isPoint = false;
                break;
            case Judge.Strike:
                _countBoard.Strike();
                _judgeText.text = judge.ToString() + "!";
                evaluation = "S";
                SEManager.Instance.Play(SEPath.OGI_STRIKE);
                isPoint = false;
                break;
            case Judge.FourBall:
                _countBoard.OnPointAdded();
                _judgeText.text = judge.ToString() + "!";
                evaluation = "FB";
                isPoint = true;
                break;
        }

        if (_countBoard.ConfirmStatus(out var advanceJudge))
        {
            SetScore(advanceJudge);
            return;
        }
        
        TextAnimation(isPoint, _pointByJudge[judge]);
        StartCoroutine(gameManager.OnEvaluationing(isHit));

        switch (data.mode)
        {
            case DataScriptable.Mode.TwoPlayer: case DataScriptable.Mode.Network:
                break;
            case DataScriptable.Mode.Normal: case DataScriptable.Mode.BarrierFree:case DataScriptable.Mode.Universal:
                totalWhiteScore += _pointByJudge[judge];
                evaluationChild = Instantiate(evaluationChildPrefab, evaluationContent);
                evaluationChild.transform.GetChild(3).GetComponent<TextMeshProUGUI>().text = (evaluationContent.transform.childCount - 1).ToString();
                if (_pointByJudge[judge] > 0)
                    evaluationChild.transform.GetChild(4).GetComponent<TextMeshProUGUI>().color = colors[_pointByJudge[judge] - 1];
                evaluationChild.transform.GetChild(4).GetComponent<TextMeshProUGUI>().text = evaluation;
                evaluationChild.transform.GetChild(5).GetComponent<TextMeshProUGUI>().text = _pointByJudge[judge].ToString();
                frequenceCount++;
                frequenceText.text = frequenceCount.ToString() + "‰ñ";
                totalWhiteScore -= _pointByJudge[judge];
                break;
            case DataScriptable.Mode.Evaluation:
                evaluationChild = Instantiate(evaluationChildPrefab, evaluationContent);
                points.Add(100 - Math.Abs(GameObject.Find("Indicator").transform.rotation.z * 200));
                _judgeText.text = points[points.Count - 1].ToString("N1");
                evaluationChild.transform.GetChild(3).GetComponent<TextMeshProUGUI>().text = (evaluationContent.transform.childCount - 1).ToString();
                if (_pointByJudge[judge] > 0)
                    evaluationChild.transform.GetChild(4).GetComponent<TextMeshProUGUI>().color = colors[_pointByJudge[judge] - 1];
                evaluationChild.transform.GetChild(4).GetComponent<TextMeshProUGUI>().text = evaluation;
                evaluationChild.transform.GetChild(5).GetComponent<TextMeshProUGUI>().text = points[points.Count - 1].ToString("N1");
                frequenceCount++;
                frequenceText.text = frequenceCount.ToString() + "‰ñ";
                totalWhiteScore -= _pointByJudge[judge];
                break;
        }
    }

    public void OnResetBall()
    {
        _judgeText.text = "";
    }

    private void TextAnimation(bool _isPoint, int _score)
    {
        if (_isPoint)
        {
            if(isIn)
                ChangeTeamPoint(_score, PlayerRegister.TeamName.White); 
            else
                ChangeTeamPoint(_score, PlayerRegister.TeamName.Red);           
            var addPointPanel = Instantiate(addPointPanelPrefab, this.transform.GetChild(0).transform);
            addPointPanel.GetComponent<AddPointPanel>().SetAnimation(_score);
            DOVirtual.DelayedCall(2, () => 
            {
                SEManager.Instance.Play(SEPath.ADD_POINT);
            });
        }
    }

    public void OnGameSet(List<float> buttonClickTime, List<float> buttonClickOutTime, List<float> startTime)
    {
        _judgeText.text = "";
        _buttonClickTime = buttonClickTime;
        _buttonClickOutTime = buttonClickOutTime;
        _startTime = startTime;

        if (data.mode == DataScriptable.Mode.Evaluation)
        {
            float sum = points.Sum();
            Debug.Log(sum);
            float ave = sum / points.Count;
            List<float> dev = new();
            double stDiv = 0f;
            for (int i = 0; i < points.Count; i++)
            {
                if (i < points.Count)
                {
                    dev.Add((points[i] - ave) * (points[i] - ave));
                }
            }
            stDiv = Math.Sqrt(dev.Sum() / points.Count);
            totalPointText.text = ave.ToString("N0") + "“_" + stDiv.ToString("N1");
        }
        else
        {
            totalPointText.text = totalWhiteScore.ToString();
        }

        if (data.mode == DataScriptable.Mode.Network)
        {
            evaluationChild = Instantiate(evaluationChildPrefab, evaluationContent);
            evaluationChild.transform.GetChild(3).GetComponent<TextMeshProUGUI>().text = "”’";
            evaluationChild.transform.GetChild(4).GetComponent<TextMeshProUGUI>().text = totalWhiteScore.ToString();
            evaluationChild.transform.GetChild(5).GetComponent<TextMeshProUGUI>().text = totalRedScore.ToString();
            totalPointText.text = totalWhiteScore.ToString() + ":" + totalRedScore.ToString();
        }
    }

    IEnumerator SetFireWorks()
    {
        fireWorks.SetActive(true);
        yield return new WaitForSeconds(5f);
        fireWorks.SetActive(false);
    }

    public async void RegistRanking()
    {
        if(data.mode == DataScriptable.Mode.Normal)
            await FindObjectOfType<AppInfoManager>().ConfirmRegist(totalPointText.text);
        else if(data.mode == DataScriptable.Mode.Evaluation) 
            FindObjectOfType<AppInfoManager>().ConfirmVibration($"({String.Join(",", points)})", $"({String.Join(",", _startTime)})", $"({String.Join(",", _buttonClickTime)})", $"({String.Join(",", _buttonClickOutTime)})");
    }
}
