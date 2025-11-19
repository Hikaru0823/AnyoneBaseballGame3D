using DG.Tweening;
using KanKikuchi.AudioManager;
using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class PitchManager : MonoBehaviour
{
    [SerializeField] GameObject ballPrefab;
    [SerializeField] GameObject board;
    [SerializeField] GameObject pitcher;
    [SerializeField] DataScriptable _data;
    [SerializeField] RectTransform batMoveCanvas;
    //[SerializeField] Image expandGage;
    [SerializeField] GameObject indicator;
    [SerializeField] Slider pichTypeSlider;
    [SerializeField] Canvas pichTypeCanvas;
    [SerializeField] TextMeshProUGUI pichTypeText;
    [SerializeField] Image pichWaitGaze;

    public float angularVelocity = 2.5f;
    
    private bool isRotateAxis = false;
    private bool isRotate = false;
    private bool isWobblingAxis = true;
    [NonSerialized] public bool isWobbling = false;
    private float wobblingAxis = 0;
    [NonSerialized] public bool isPichTypeSelect = false;
    private bool isPichTypeSelectAxis = true;
    private bool is2PPichTypeSelect = false;
    private bool isBallWait = false;
    bool isThrew = false;
    int randomTimeNum;
    float time;
    float pichWaitTime;
    int pitcIndex = 1;
    string pichType = "Straight";
    GameObject ball;
    Vector3 uniBallPos = new Vector3(-6, 1, 5);
    Vector3 normalBallPos = new Vector3(48, 1, 0);
    Vector3 evaBallPos = new Vector3(0, 0, 0);
    Vector3 initBallPos = new Vector3();
    SoundsDirector soundsDirector;
    Animator pitcherAnimator;
    Vector3 rightBatMoveCanvasPos = new Vector3(-8.7f, 0.3f, -4.5f);
    Vector3 leftBatMoveCanvasPos = new Vector3(-8.7f, 0.3f, 4.5f);

    private void Start()
    {
        angularVelocity = _data.angularVelocity;
        soundsDirector = GameObject.FindFirstObjectByType<SoundsDirector>();
        switch (_data.mode)//enum
        {
            case DataScriptable.Mode.Normal:
                pitcher.SetActive(true);
                initBallPos = normalBallPos;
                pitcherAnimator = pitcher.GetComponent<Animator>();
                break;
            case DataScriptable.Mode.Universal:
                board.SetActive(true);
                isRotate = true;
                initBallPos = uniBallPos;
                Debug.Log("a");
                //ball = Instantiate(ballPrefab, initBallPos, Quaternion.identity, this.transform);
                break;
            case DataScriptable.Mode.BarrierFree:
                board.SetActive(true);
                initBallPos = new Vector3(-10f, 0, 0);
                //ball = Instantiate(ballPrefab, initBallPos, Quaternion.identity, this.transform);
                ChangeButterPos();
                break;
            case DataScriptable.Mode.Evaluation:
                indicator.transform.parent.gameObject.SetActive(true);
                isWobbling = true;
                initBallPos = evaBallPos;
                //ball = Instantiate(ballPrefab, initBallPos, Quaternion.identity, this.transform);
                break;
            case DataScriptable.Mode.TwoPlayer:
                pitcher.SetActive(true);
                initBallPos = normalBallPos;
                pitcherAnimator = pitcher.GetComponent<Animator>();
                pichTypeText.text = pichType;
                break;
            case DataScriptable.Mode.Network:
                break;
            default:
                break;
        }
    }

    public void GameStart()
    {
        switch (_data.mode)//enum
        {
            case DataScriptable.Mode.Normal:
                StartCoroutine(PrepareThrewBall());
                break;
            case DataScriptable.Mode.TwoPlayer:
                is2PPichTypeSelect = true;
                break;
            default:
                break;
        }
    }

    private void FixedUpdate()
    {
        if (!_data.isLoggerEnable)
            return;

        if (isRotate)
        {
            if (isRotateAxis)
                this.transform.Rotate(Vector3.up * angularVelocity, Space.World);
            else
                this.transform.Rotate(Vector3.down * angularVelocity, Space.World);
        }
        if(isWobbling)
        {
            if(isWobblingAxis)
            {
                wobblingAxis -= Time.deltaTime * 45;
                indicator.transform.rotation = Quaternion.Euler(new Vector3(90, 0, wobblingAxis));
                //indicator.transform.Rotate(Vector3.back / 1.5f);
                if(indicator.transform.rotation.z < -0.25f)
                    isWobblingAxis = false;
            }
            else
            {
                wobblingAxis += Time.deltaTime * 45;
                indicator.transform.rotation = Quaternion.Euler(new Vector3(90, 0, wobblingAxis));
                //indicator.transform.Rotate(Vector3.forward / 1.5f);
                if (indicator.transform.rotation.z > 0.25f)
                    isWobblingAxis = true;
            }
        }
        if(isPichTypeSelect)
        {
            if (isPichTypeSelectAxis)
            {
                pichTypeSlider.value += Time.deltaTime / 2;
                if (pichTypeSlider.value == 1)
                    isPichTypeSelectAxis = false;
            }
            else
            {
                pichTypeSlider.value -= Time.deltaTime / 2;
                if (pichTypeSlider.value == 0)
                    isPichTypeSelectAxis = true;
            }
        }
        if(is2PPichTypeSelect && _data.isLoggerEnable && !isThrew)
        {
            pichWaitTime += Time.deltaTime;
            pichWaitGaze.fillAmount = pichWaitTime / _data.pichWaitTime;
            if (pichWaitGaze.fillAmount == 1)
            {
                StartCoroutine(PrepareThrewBall());
                pichWaitGaze.fillAmount = 0; 
                pichWaitTime = 0;
            }
        }
    }

    private void Update()
    {
        if(isBallWait)
        {
            time += Time.deltaTime;
            //expandGage.fillAmount = (1/ (float)randomTimeNum) * time;
            if (time > randomTimeNum)
            {
                time = 0;
                isBallWait = false;
            }
        }

        var keyboard = Keyboard.current;
        if (keyboard != null)
        {    
            if (_data.mode == DataScriptable.Mode.TwoPlayer && !isThrew)
            {
                if (Input.GetKeyDown(_data.KeyCodes[0].ToLower()))
                {
                    StartCoroutine(PrepareThrewBall());
                }
                if (Input.GetKeyDown(_data.KeyCodes[1].ToLower()))
                {
                    ChangePichType();
                }
                if (Input.GetKeyDown(_data.KeyCodes[2].ToLower()))
                {
                    pichTypeText.enabled = !pichTypeText.enabled;
                }
                if (Input.GetKeyDown(_data.KeyCodes[3].ToLower()))
                {
                    ChangePichType();
                }
            }
        }
    }

    public void ChangeButterPos()
    {
        if (_data.isButterPos)
            batMoveCanvas.localPosition = rightBatMoveCanvasPos;
        else
            batMoveCanvas.localPosition = leftBatMoveCanvasPos;
    }

    public void SetIndicatorRot()
    {
        if (_data.isLoggerEnable == false || !isWobbling)
            return;
        isWobbling = false;
        FindObjectOfType<Ball>().indicatorRot = new Vector3((float)Math.Cos(wobblingAxis * Math.PI / 180), 0.5f, (float)Math.Sin(wobblingAxis * Math.PI / 180)) * 80;
    }

    public void ChangePichType()
    {
        pitcIndex++;
        switch(pitcIndex)
        {
            case 1:
                pichType = "Straight";
                break;
            case 2:
                pichType = "Curve";
                break;
            case 3:
                pichType = "Slow";
                pitcIndex = 0;
                break;
        }
        pichTypeText.text = pichType;
    }

    public IEnumerator PrepareThrewBall()
    {
        System.Random random = new System.Random();
        randomTimeNum = random.Next(3, 5);
        //randomTimeNum = 3;
        //expandGage.fillAmount = 0;
        isBallWait = true;
        isThrew = true;
        pichTypeCanvas.enabled = false;

        if (_data.mode != DataScriptable.Mode.TwoPlayer)
            yield return new WaitForSeconds(randomTimeNum - 1.5f);
        pitcherAnimator.SetBool("isThrow", true);
        //ThrewBall();
    }

    public void ThrewBall()
    {
        ball = Instantiate(ballPrefab, initBallPos, Quaternion.identity, this.transform);
        FindObjectOfType<BaseBallBat>().isThrew = true;
        
        switch (pichType)
        {
            case "Straight":
                ball.GetComponent<Ball>().isStrike = true;
                ball.GetComponent<Rigidbody>().AddForce(Vector3.left * 80, ForceMode.Impulse);
                break;
            case "Curve":
                if(FindObjectOfType<BaseBallBat>().transform.position.z > 0)
                    ball.GetComponent<Ball>().isLeft = false;
                else
                    ball.GetComponent<Ball>().isLeft=true;
                ball.GetComponent<Ball>().isStrike = false;
                ball.GetComponent<Rigidbody>().AddForce(Vector3.left * 60, ForceMode.Impulse);
                break;
            case "Slow":
                ball.GetComponent<Ball>().isStrike = true;
                ball.GetComponent<Rigidbody>().AddForce(Vector3.left * 50, ForceMode.Impulse);
                break;
        }
        SEManager.Instance.Play(SEPath.OGI_THREW);
        SEManager.Instance.Play(SEPath.THREW_BALL);
        pitcherAnimator.SetBool("isThrow", false);
    }

    public IEnumerator PichSelectStart()
    {
        pichTypeSlider.gameObject.SetActive(true);
        yield return new WaitForSeconds(1);
        isPichTypeSelect = true;
    }

    public string PichType(string secretPichType = "None", string aikapin = "")
    {
        if (!isPichTypeSelect)
            return "";
        string pichType;
        isPichTypeSelect = false;

        if (secretPichType != "None")
        {
            pichTypeSlider.gameObject.SetActive(false);
            return secretPichType;
        }

        if (pichTypeSlider.value < 0.25)
        {
            pichType = "Curve";
            if (aikapin == "aikapinCha")
                pichType = "Leave";
        }
        else if (pichTypeSlider.value > 0.75)
        {
            pichType = "Slow";
            if (aikapin == "aikapinCha")
                pichType = "Vanish";
        }
        else
        {
            pichType = "Straight";
            if (aikapin == "aikapinCha")
                pichType = "Fast";
        }

        pichTypeSlider.gameObject.SetActive(false);
        FindObjectOfType<NBaseBallBat>().ChangeIsThrewRPC();

        return pichType;
    }

    public void OnResetBall()
    {
        switch (_data.mode)//enum
        {
            case DataScriptable.Mode.Normal:
                StartCoroutine(PrepareThrewBall());
                break;
            case DataScriptable.Mode.Universal:
                board.transform.rotation = Quaternion.identity;
                ball = Instantiate(ballPrefab, initBallPos, Quaternion.identity, this.transform);
                break;
            case DataScriptable.Mode.BarrierFree:
                board.transform.rotation = Quaternion.identity;
                ball = Instantiate(ballPrefab, initBallPos, Quaternion.identity, this.transform);
                break;
            case DataScriptable.Mode.Evaluation:
                ball = Instantiate(ballPrefab, initBallPos, Quaternion.identity, this.transform);
                wobblingAxis = 45;
                indicator.transform.rotation = Quaternion.Euler(new Vector3(90, 0, 45));
                DOVirtual.DelayedCall(0.5f, () => { isWobbling = true; });
                break;
            case DataScriptable.Mode.TwoPlayer:
                FindObjectOfType<BaseBallBat>().isThrew = false;
                FindObjectOfType<BaseBallBat>().isSwingThrewing = false;
                pichTypeCanvas.enabled = true;
                is2PPichTypeSelect = true;
                isThrew = false;
                pichWaitGaze.fillAmount = 0;
                pichWaitTime = 0;
                break;
            case DataScriptable.Mode.Network:
                StartCoroutine(PichSelectStart());
                break;
            default:
                break;
        }       
    }
}
