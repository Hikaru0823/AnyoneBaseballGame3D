using Cysharp.Threading.Tasks;
using DG.Tweening;
using ScriptableEvent;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using System.IO;
using System.Data.Common;
using UnityEngine.EventSystems;
using System;
using KanKikuchi.AudioManager;
using Fusion;
using Unity.VisualScripting;

public class GameManager : MonoBehaviour
{
    public enum GameState
    {
        BeforeGameStart, Pause, Waiting, Hitted, Evaluationing, AfterGameSet
    }
    public static GameState gameState { get; private set; } = GameState.BeforeGameStart;
    [SerializeField] private CameraController _cameraController;
    [SerializeField] private EventSystem _eventSystem;
    [SerializeField] private UIManager _uiManager;
    [SerializeField] private Canvas waccacanvas;

    public PitchManager pitcherManager;
    public ScoreDirector scoreDirector;
    public NetworkGameManager networkGameManager;
    [SerializeField] private GameObject baseBallBatPrefab;

    [SerializeField] private Heatmaps heatmaps;
    [SerializeField] private GameObject eyeTrackLine;

    [SerializeField] private DataScriptable data;

    [SerializeField] private GameObject defence;
    [SerializeField] private Image nextgaze;


    private IEnumerator _enumerator;

    int activeCanvasCount = 0;
    int GameSetCount = 0;
    int totalFrequenceCount = 0;
    int _batterBoxCount = 0;

    bool _isEvaluationing = false;
    bool isGameSet = false;
    private bool isShadowCast = true;

    PlayerRegister.PlayerMode mode;
    private readonly List<Vector2> coords = new();
    List<float> _buttonClickTime = new();
    List<float> _buttonClickOutTime = new();
    List<float> _startTime = new();
    private float gameTime = 0;
    private bool isReciveControl = false;

    BaseBallBat baseBallBat;

    void Start()
    {
        //?��ŏ�?��Ɏ擾
        data.isLoggerEnable = false;

        switch (data.mode)
        {
            case DataScriptable.Mode.Network:
                return;
            default:
                if (!data.isDefence)
                    defence.SetActive(false);
                baseBallBat = Instantiate(baseBallBatPrefab).GetComponent<BaseBallBat>();
                StartCoroutine(GameStartRoutine());
                break;
        }
    }

    public IEnumerator GameStartRoutine(PlayerRegister.PlayerMode playerMode = PlayerRegister.PlayerMode.Batter)
    {
        FindObjectOfType<NameInput>().transform.parent.GetComponent<Canvas>().enabled = false;

        yield return _cameraController.StartAnimation(data.mode);
        //_uiManager.GameStartUI();
        scoreDirector.GameStartUI();
        //pitcherManager.GameStart();
        data.isLoggerEnable = true;
        switch (data.mode)
        {
            case DataScriptable.Mode.Network:
                _uiManager.GameStartUI();
                mode = playerMode;
                //pitcherManager.GameStart();
                if (playerMode == PlayerRegister.PlayerMode.Pitcher)
                    StartCoroutine(pitcherManager.PichSelectStart());
                else if (playerMode == PlayerRegister.PlayerMode.Observer)
                    _uiManager.ObserverUI(true, "観察者");
                break;
            default:
                StartCoroutine(OnEvaluationing(false));
                break;
        }
        if (data.isEndless)
        {
            data.isLoggerEnable = false;
        }
    }

    void Update()
    {
        if (data.isLoggerEnable)
        {
            Pointer pointer = Pointer.current;
            gameTime += Time.deltaTime;

            if (pointer != null)
            {
                Vector2 position = pointer.position.ReadValue();
                this.coords.Add(position);
            }
        }


        var keyboard = Keyboard.current;
        if (keyboard != null)
        {
            if (data.isDefaultKey == 1)
            {
                if (Input.GetMouseButtonDown(0) || keyboard.spaceKey.wasPressedThisFrame || keyboard.enterKey.wasPressedThisFrame || Input.GetKeyDown(KeyCode.JoystickButton0)
                || Input.GetKeyDown(KeyCode.JoystickButton1) || Input.GetKeyDown(KeyCode.JoystickButton2) || Input.GetKeyDown(KeyCode.JoystickButton3) || Input.GetKeyDown(KeyCode.JoystickButton4)
                || Input.GetKeyDown(KeyCode.JoystickButton5) || Input.GetKeyDown(KeyCode.JoystickButton6) || Input.GetKeyDown(KeyCode.JoystickButton7) || Input.GetKeyDown(KeyCode.JoystickButton8)
                || Input.GetKeyDown(KeyCode.JoystickButton9) || Input.GetKeyDown(KeyCode.JoystickButton10) || Input.GetKeyDown(KeyCode.JoystickButton11) || Input.GetKeyDown(KeyCode.JoystickButton12)
                || Input.GetKeyDown(KeyCode.JoystickButton13))
                {
                    if (!data.isLoggerEnable)
                        return;
                    ButtonPressed();
                }
            }
            else
            {
                if (Input.GetKeyDown(data.KeyCodes[4].ToLower()))
                {
                    if (!data.isLoggerEnable)
                        return;
                    ButtonPressed();
                }
            }

            if (keyboard.escapeKey.wasReleasedThisFrame)
            {
                SEManager.Instance.Play(SEPath.CANCEL);
                if (!isGameSet)
                {
                    GameObject[] escCanvas = GameObject.FindGameObjectsWithTag("ESCtoClose");
                    foreach (GameObject canvas in escCanvas)
                    {
                        if (canvas.GetComponent<Canvas>().enabled)
                        {
                            activeCanvasCount++;
                            canvas.GetComponent<Canvas>().enabled = false;
                        }
                    }
                }

                if(activeCanvasCount == 0)
                {
                    if (data.mode == DataScriptable.Mode.Network)
                        _uiManager.ExitDiaLogUI();
                    else
                        Exitgame();
                }
                activeCanvasCount = 0;
            }
            if(keyboard.rKey.wasReleasedThisFrame)
            {
                RetryGame();
            }
            if(keyboard.tKey.wasReleasedThisFrame)
            {
                if (data.mode == DataScriptable.Mode.Network)
                    _uiManager.ReturnDiaLogUI();
                else
                    ReturnTitle();
            }
            if (keyboard.sKey.wasReleasedThisFrame)
            {
                isShadowCast = !isShadowCast;
                if (!isShadowCast)
                {
                    SEManager.Instance.Play(SEPath.CANCEL);
                    foreach (var skin in FindObjectsOfType<SkinnedMeshRenderer>())
                        skin.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
                    foreach (var mesh in FindObjectsOfType<MeshRenderer>())
                        mesh.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
                }
                else
                {
                    SEManager.Instance.Play(SEPath.DICIDE);
                    foreach (var skin in FindObjectsOfType<SkinnedMeshRenderer>())
                    skin.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.On;
                    foreach (var mesh in FindObjectsOfType<MeshRenderer>())
                        mesh.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.On;
                }           
            }

            if (_isEvaluationing && data.mode != DataScriptable.Mode.Network)
            {
                if (Input.GetMouseButtonDown(0) || keyboard.spaceKey.wasReleasedThisFrame || keyboard.enterKey.wasReleasedThisFrame || Input.GetKeyUp(KeyCode.JoystickButton0)
                || Input.GetKeyUp(KeyCode.JoystickButton1) || Input.GetKeyUp(KeyCode.JoystickButton2) || Input.GetKeyUp(KeyCode.JoystickButton3) || Input.GetKeyUp(KeyCode.JoystickButton4)
                || Input.GetKeyUp(KeyCode.JoystickButton5) || Input.GetKeyUp(KeyCode.JoystickButton6) || Input.GetKeyUp(KeyCode.JoystickButton7) || Input.GetKeyUp(KeyCode.JoystickButton8)
                || Input.GetKeyUp(KeyCode.JoystickButton9) || Input.GetKeyUp(KeyCode.JoystickButton10) || Input.GetKeyUp(KeyCode.JoystickButton11) || Input.GetKeyUp(KeyCode.JoystickButton12)
                || Input.GetKeyUp(KeyCode.JoystickButton13))
                {
                    OnResetBall();
                }
            }
        }
    }


    public void OnButtonClicked(Button button)
    {
        switch (button.name)
        {
            case "ExitButton":
                if (!data.isEyeMoTActive)
                    return;
                if (data.mode == DataScriptable.Mode.Network)
                    _uiManager.ExitDiaLogUI();
                else
                    Exitgame();
                break;
            case "ReturnButton":
                if (data.mode == DataScriptable.Mode.Network)
                    _uiManager.ReturnDiaLogUI();
                else
                    ReturnTitle();
                break;
            case "RetryButton":
                Time.timeScale = 1;
                RetryGame();
                break;
            case "EvaluationReturnButton":
                //soundsDirector.OnPlaySE(transform.position, 1);
                //resultCanvas.enabled = false;
                //Time.timeScale = 1.0f;
                break;
            case "ChangeButterButton":
                SEManager.Instance.Play(SEPath.DICIDE);
                data.isButterPos = !data.isButterPos;
                baseBallBat.GetComponent<BaseBallBat>().ChangeBatterPos(data.isButterPos);               
                break;
        }
    }


    public void OnHitBall()
    {
        _uiManager.HitBallUI();

        _cameraController.CameraAnimation(data.mode);
    }
    
    public void OnCatchBall()
    {
        _uiManager.CatchBallUI();
    }

    public void OnOutButter(int outCount)
    {
        string changeText;

        if (outCount == 3)
        {
            totalFrequenceCount++;
            changeText = "Change!";
            scoreDirector.ChangeFrequence();
        }
        else
            changeText = "ButterChange!";

        if (data.mode == DataScriptable.Mode.Network || (data.mode == DataScriptable.Mode.TwoPlayer && outCount == 3))
        {
            if(data.mode == DataScriptable.Mode.Network)
                networkGameManager.OutButter(outCount);
            StartCoroutine(_uiManager.OutButterUI(changeText));
        }
    }

    public void BatterBoxMove()
    {
        string changeText;
        changeText = "ButterChange!";
        _batterBoxCount++;

        if (_batterBoxCount > 2)
        {
            totalFrequenceCount++;
            if(totalFrequenceCount == 6)
                return;
            changeText = "Change!";
            scoreDirector.ChangeFrequence();
        }
        Debug.Log(_batterBoxCount);
        networkGameManager.OutButter(_batterBoxCount);
        StartCoroutine(_uiManager.OutButterUI(changeText));

        if(_batterBoxCount > 2)
            _batterBoxCount = 0;
    }

    public IEnumerator OnEvaluationing(bool isHit)
    {
        if (isHit && data.mode == DataScriptable.Mode.Network)
            BatterBoxMove();
        _isEvaluationing = true;
        switch (data.mode)
        {
            case DataScriptable.Mode.Network:
                _enumerator = _uiManager.EvaluationingStart(4.5f);
                break;
            default:
                _enumerator = _uiManager.EvaluationingStart(3f);
                break;
        }

        yield return _enumerator;
        if(!_isEvaluationing)
            yield break;
        _isEvaluationing = false;

        OnResetBall();
    }
    public void OnResetBall()
    {
        data.isLoggerEnable = true;
        isReciveControl = true;
        _startTime.Add(gameTime);

        (_enumerator as IDisposable)?.Dispose();
        StopCoroutine(_enumerator);
        _isEvaluationing = false;

        if (GameSetCount == 9 && data.mode != DataScriptable.Mode.Network && data.mode != DataScriptable.Mode.TwoPlayer)
        {
            OnGameSet();
            return;
        }
        else if(totalFrequenceCount == 6)
        {
            OnGameSet();
            return;
        }

        switch (data.mode)
        {
            case DataScriptable.Mode.Network:
                networkGameManager.OnResetball();
                break;
            default:
                baseBallBat.OnResetBall();
                pitcherManager.OnResetBall();
                break;
        }

        _uiManager.ResetUI();
        scoreDirector.OnResetBall();
        _cameraController.MoveToWaitingPos(data.mode);
        GameSetCount++;
    }

    public void OnGameSet()
    {
        data.isLoggerEnable = false;
        _cameraController.MoveToWaitingPos(data.mode);
        scoreDirector.OnGameSet(_buttonClickTime, _buttonClickOutTime, _startTime);
        ShowHeatMap();
        _uiManager.GameSetUI();
        isGameSet = true;

        SEManager.Instance.Play(SEPath.OGI_GAMESET);

        if (data.isEndless)
        {
            StartCoroutine(NextGameRoutine());
        }
    }

    private IEnumerator NextGameRoutine()
    {
        for (int i = 0; i < 5; i++)
        {
            nextgaze.fillAmount = i / 4f;
            yield return new WaitForSeconds(1.0f);
        }
        SEManager.Instance.Play(SEPath.CANCEL);
        FadeManager.Instance.LoadScene("GameScene", 0.5f);
    }

    public void ButtonPressed()
    {
        // if (isReciveControl)
        // {
        //     _buttonClickTime.Add(gameTime);
        //     isReciveControl = false;
        // }
        // else
        //     _buttonClickOutTime.Add(gameTime);

        if (_eventSystem.currentSelectedGameObject != null)
            if (_eventSystem.currentSelectedGameObject.tag == "NotSwing")
                return;

        if (_isEvaluationing || isGameSet)
            return;

        switch (data.mode)//enum
        {
            case DataScriptable.Mode.Evaluation:
                pitcherManager.SetIndicatorRot();
                baseBallBat.SwingBat();
                break;
            case DataScriptable.Mode.Network:
                networkGameManager.isBtnPressed = true;
                break;
            default:
                baseBallBat.SwingBat();
                break;
        }
    }

    public async void ShowHeatMap()
    {
        if (data.isEyeMoTActive)
        {
            await heatmaps.SetHeatmaps(coords, new int[] { Screen.width, Screen.height }, true, true, false);
            return;
        }

        var line = eyeTrackLine.GetComponent<LineRenderer>();
        var eyeTrackLineRect = eyeTrackLine.GetComponent<RectTransform>();
        line.positionCount = coords.Count;
        for (int i = 0; i < coords.Count; i++)
        {
            var worldCharts3d = coords[i];
            worldCharts3d = new Vector3(worldCharts3d.x - eyeTrackLineRect.rect.width / 2, worldCharts3d.y - eyeTrackLineRect.rect.height / 2, 0f);
            line.SetPosition(i, worldCharts3d);
        }
    }

    public void Exitgame()
    {
        SEManager.Instance.Play(SEPath.CANCEL);
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
                    Application.Quit();
#endif
    }

    public void ReturnTitle()
    {
        Time.timeScale = 1;
        if (data.mode == DataScriptable.Mode.Network)
            Destroy(FindObjectOfType<NetworkRunner>().gameObject);
        SEManager.Instance.Play(SEPath.CANCEL);
        FadeManager.Instance.LoadScene("TitleScene", 1.0f);
    }

    public void RetryGame()
    {
        if (data.mode == DataScriptable.Mode.Network)
            if(FindObjectOfType<NetworkRunner>().gameObject)
                Destroy(FindObjectOfType<NetworkRunner>().gameObject);
        SEManager.Instance.Play(SEPath.CANCEL);
        FadeManager.Instance.LoadScene("GameScene", 1.0f);
    }

    #region Wakka
    public void WaccaPlay()
    {
        StartCoroutine(WaccaPlayer());
    }

    public IEnumerator WaccaPlayer()
    {
        BGMManager.Instance.Play(BGMPath.WACCA);
        waccacanvas.enabled = true;

        yield return new WaitForSeconds(12);
        if (data.mode == DataScriptable.Mode.Network)
            Destroy(FindObjectOfType<NetworkRunner>().gameObject);
        SEManager.Instance.Play(SEPath.CANCEL);
        FadeManager.Instance.LoadScene("TitleScene", 1.0f);
    }
    #endregion
}
