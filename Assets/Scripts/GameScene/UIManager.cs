using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.InputSystem;
using System;

public class UIManager : MonoBehaviour
{
    [SerializeField] private DataScriptable _data;

    [SerializeField] private Panel _leftHidePanel;
    [SerializeField] private Panel _rightHidePanel;
    [SerializeField] private Panel _upHidePanel;
    [SerializeField] private Panel _downHidePanel;
    [SerializeField] private Panel _pressAnyKeyPanel;
    [SerializeField] private Panel changePanel;
    [SerializeField] private Panel _judgeTextPanel;
    [SerializeField] private Panel _resultPanel;
    [SerializeField] private Panel _exitDialodPanel;
    [SerializeField] private Panel _returnDialodPanel;
    public Panel errorPanel;

    [SerializeField] private Canvas pichTypeCanvas;
    [SerializeField] private Canvas waccacanvas;
    [SerializeField] private Canvas _heatmapCacanvas;

    public Image hideImage;
    [SerializeField] private GameObject p2Panel;
    [SerializeField] private TextMeshProUGUI[] keyCodeTexts;
    [SerializeField] private TextMeshProUGUI _pressAnyKeyTexts;
    [SerializeField] private GameObject changeButterButton;
    [SerializeField] private GameObject countBoardPanel;
    [SerializeField] private SwingButton swingButtonLeft;
    [SerializeField] private SwingButton swingButtonRight;
    [SerializeField] private TextMeshProUGUI _observeText;
    [SerializeField] private GameObject _shoewResultButton;
    //[SerializeField] private GameObject retryButton;
    //[SerializeField] private GameObject heatMapButton;

    [SerializeField] private TMP_Text timeLimitText;
    [SerializeField] private GameObject _rankingButton;
    [SerializeField] private GameObject _nextPitcherImage;
    [SerializeField] private TextMeshProUGUI[] nextPlayerTexts;
    [SerializeField] private RawImage[] nextPlayerRawImages;

    private bool _isObserve = false;
    private IEnumerator _enumrator;


    void Start()
    {
        for (int i = 0; i < keyCodeTexts.Length; i++)
        {
            keyCodeTexts[i].text = _data.KeyCodes[i];
            if (_data.isDefaultKey == 1 && i == 4)
                keyCodeTexts[i].text = "スペースキー\nエンターキー\nジョイスティック";
        }

        switch (_data.mode)//enum
        {
            case DataScriptable.Mode.TwoPlayer:
                p2Panel.SetActive(true);
                break;
            case DataScriptable.Mode.Network:
                changeButterButton.SetActive(false);
                _pressAnyKeyTexts.enabled = false;
                break;
            default:
                break;
        }
    }

    private void Update()
    {
        var keyboard = Keyboard.current;
        if (keyboard != null)
        {
            if(keyboard.enterKey.wasPressedThisFrame)
            {
                if(GateUI(_returnDialodPanel) || GateUI(_exitDialodPanel))
                    hideImage.enabled = false;
            }
        }
    }

    public void GameStartUI()
    {
        ShowUI();
        switch (_data.mode)
        {
            case DataScriptable.Mode.TwoPlayer:
                pichTypeCanvas.enabled = true;
                break;
            case DataScriptable.Mode.Network:
                break;
            default:
                break;
        }
    }

    public void HitBallUI()
    {
        HideUI();
    }
    public void CatchBallUI()
    {
        HideUI();
    }

    public IEnumerator EvaluationingStart(float waitTime)
    {
        var time = 0f;
        _pressAnyKeyPanel.SetVisible(true);
        _judgeTextPanel.SetVisible(true);
        while (time < waitTime)
        {
            timeLimitText.text = (waitTime - time).ToString("N1");
            yield return new WaitForSeconds(0.1f);
            time += 0.1f;
        }
    }

    public void ResetUI()
    {
        ShowUI();
        GateUI(_pressAnyKeyPanel);
        GateUI(_judgeTextPanel);
    }

    public void GameSetUI()
    {
        HideUI();
        ObserverUI(false, "");
        swingButtonLeft.gameObject.transform.parent.gameObject.SetActive(false);
        swingButtonRight.gameObject.transform.parent.gameObject.SetActive(false);
        GateUI(_pressAnyKeyPanel);
        GateUI(_judgeTextPanel);
        _resultPanel.SetVisible(true);
        _heatmapCacanvas.enabled = true;
        if(_data.mode == DataScriptable.Mode.Normal)
        {    
            _rankingButton.GetComponentInChildren<TextMeshProUGUI>().text = "ランキングへ登録";
            _rankingButton.SetActive(true);
        }
        else if(_data.mode == DataScriptable.Mode.Evaluation)
        {
            _rankingButton.GetComponentInChildren<TextMeshProUGUI>().text = "データを送信";
            _rankingButton.SetActive(true);
        }
        else
            _rankingButton.SetActive(false);
    }

    public IEnumerator OutButterUI(string text)
    {
        //_nextPitcherImage.SetActive(false);
        nextPlayerTexts[0].color = Color.black;
        nextPlayerTexts[1].color = Color.black;

        yield return new WaitForSeconds(1.5f);
        changePanel.SetVisible(true);
        yield return new WaitForSeconds(3);
        changePanel.SetVisible(false);
    }

    public void SetChangePanel(string nextBatter, string nextPitcher, Texture batterTexture, Texture pitcherTexture)
    {
        if (nextPitcher != "None")
        {
            nextPlayerTexts[0].text = nextPitcher;
            nextPlayerRawImages[0].texture = pitcherTexture;
        }

        if (nextBatter != "None")
        {
            nextPlayerTexts[1].text = nextBatter;
            nextPlayerRawImages[1].texture = batterTexture;
        }
    }


    public void VisibleResultPanel()
    {
        _shoewResultButton.SetActive(_resultPanel.isShowing);
        _resultPanel.SetVisible(!_resultPanel.isShowing);
    }

    private void ShowUI()
    {
        _leftHidePanel.SetVisible(true);
        _rightHidePanel.SetVisible(true);
        _upHidePanel.SetVisible(true);
        _downHidePanel.SetVisible(true);
    }

    private void HideUI()
    {
        _leftHidePanel.SetVisible(false);
        _rightHidePanel.SetVisible(false);
        _upHidePanel.SetVisible(false);
        _downHidePanel.SetVisible(false);
    }

    public void ObserverUI(bool isVisible, string text)
    {
        _observeText.text = text;
        if(_isObserve == isVisible)
            return;
        _isObserve = isVisible;
        swingButtonLeft.gameObject.transform.parent.gameObject.SetActive(!isVisible);
        swingButtonRight.gameObject.transform.parent.gameObject.SetActive(!isVisible);
        _observeText.gameObject.SetActive (isVisible);
        StartCoroutine(ObserverTextAnimation());
    }

    public void ExitDiaLogUI()
    {
        hideImage.enabled = !_exitDialodPanel.isShowing;
        _exitDialodPanel.SetVisible(!_exitDialodPanel.isShowing);
    }

    public void ReturnDiaLogUI()
    {
        hideImage.enabled = !_returnDialodPanel.isShowing;
        _returnDialodPanel.SetVisible(!_returnDialodPanel.isShowing);
    }

    public IEnumerator ObserverTextAnimation()
    {
        while(_isObserve)
        {
            yield return new WaitForSeconds(0.5f);
            _observeText.enabled = !_observeText.enabled;
            yield return new WaitForSeconds(0.5f);
        }
    }

    //開いていたら閉じて、trueを返す
    private bool GateUI(Panel ui)
    {
        if (!ui.isShowing)
            return false;
        ui.SetVisible(false);
        return true;
    }
}
