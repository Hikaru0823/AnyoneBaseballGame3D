using System.Collections;
using UnityEngine.InputSystem;
using UnityEngine;
using DG.Tweening;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using ScriptableEvent;
using TMPro;
using Unity.VisualScripting;
using Cysharp.Threading.Tasks;
using System;
using UnityEngine.SocialPlatforms;
using KanKikuchi.AudioManager;

public class BaseBallBat : MonoBehaviour
{
    //[SerializeField] private SwingButton swingButton;
    [SerializeField] private DataScriptable data;

    Vector3 rightPos = new Vector3(-8.8f, 1.9f, -9.56f);
    Quaternion rightRot = Quaternion.Euler(0, 0, 90);
    Vector3 leftPos = new Vector3(-8.8f, 1.9f, 9.56f);
    Quaternion leftRot = Quaternion.Euler(0, 0, 90);
    Vector3 uniRightPos = new Vector3(-8.8f, 1.9f, -6.56f);
    Vector3 uniLeftPos = new Vector3(-8.8f, 1.9f, 6.56f);

    [NonSerialized] public Vector3 initPos;
    Quaternion initRot;

    bool isMove = false;
    bool isSwing = false;
    bool isHit = false;
    [NonSerialized] public bool isSwingThrewing = false;
    [NonSerialized] public bool isThrew = false;

    public HingeJoint joint;
    Rigidbody rb;
    JointSpring hingeSpring;

    SoundsDirector soundsDirector;
    ScoreDirector scoreDirector;
    NBaseBallBat nBaseBallBat;
    GameManager gameManager;

    Coroutine oneMoreTimeRoutine;
    float force = 1.2f;
    float uniTime = 0f;
    public float batSinNum;

    void Start()
    {
        //�ŏ��Ɏ擾
        rb = GetComponent<Rigidbody>();
        joint = this.GetComponent<HingeJoint>();
        soundsDirector = GameObject.FindObjectOfType<SoundsDirector>();
        scoreDirector = GameObject.FindObjectOfType<ScoreDirector>();
        gameManager = GameObject.FindObjectOfType<GameManager>();
        if(data.mode == DataScriptable.Mode.Network)
            nBaseBallBat = GetComponent<NBaseBallBat>();

        if(data.mode == DataScriptable.Mode.BarrierFree)
        {
            rightPos = uniRightPos;
            leftPos = uniLeftPos;
        }

        if (data.isButterPos)
        {
            initPos = rightPos;
            initRot = rightRot;
            joint.connectedAnchor = rightPos;
            joint.axis = new Vector3(1, 0, 0);
        }
        else
        {
            initPos = leftPos;
            initRot = leftRot;
            joint.connectedAnchor = leftPos;
            joint.axis = new Vector3(-1, 0, 0);
        }

        //Hinge�ݒ�
        hingeSpring = joint.spring;
        if (data.mode == DataScriptable.Mode.Normal || data.mode == DataScriptable.Mode.TwoPlayer)
            force = 1.2f;
        else if (data.mode == DataScriptable.Mode.BarrierFree)
        {
            force = 1.5f;
            if (!data.isUniVersion)
                isMove = true;

        }
        else if(data.mode == DataScriptable.Mode.Universal)
            force = 0.8f;
        if (data.mode == DataScriptable.Mode.Network)
                force = 1.2f;
        hingeSpring.spring = 10000 * force;  //�͂̑傫��
        hingeSpring.damper = 0;  // �傫���قǑ��x��������i���C�H�j
        joint.spring = hingeSpring;  // ��L��joint�ɓn��
        initBatStatus();

        //StartCoroutine(SwingBatRoutine());
    }

    public void ChangeBatterPos(bool isButterRight)
    {
        initBatStatus();
        if (isButterRight)
        {
            initPos = rightPos;
            initRot = rightRot;
            transform.position = initPos;
            joint.connectedAnchor = initPos;
            joint.axis = new Vector3(1,0,0);
        }
        else
        {
            initPos = leftPos;
            initRot = leftRot;
            transform.position = initPos;
            joint.connectedAnchor = initPos;
            joint.axis = new Vector3(-1, 0, 0);
        }

    }

    private void FixedUpdate()
    {
        if (data.mode == DataScriptable.Mode.Network)
            return;
        if (isMove)
        {
            uniTime += Time.deltaTime;
            batSinNum = Mathf.Sin(uniTime);
            joint.connectedAnchor = initPos + Vector3.left * 2.2f + Vector3.right * 8 * batSinNum; 
        }
    }

    public void SwingBat()
    {
        if (isSwing)
            return;
        if(isHit)
            return;
        if (!data.isLoggerEnable)
            return;

        if(data.isUniVersion)
        {
            StartCoroutine(FindObjectOfType<PlayerHuman>().StartAnimation());
            FindObjectOfType<Rope>().Pull();
        }
        isMove = false;

        //�U��
        rb.freezeRotation = false;
        joint.spring = hingeSpring;
        joint.useSpring = true;
        isSwing = true;
        if(isThrew)
            isSwingThrewing = true;


        foreach (SwingButton button in FindObjectsOfType<SwingButton>())
            button.OnPress();

        if (data.mode == DataScriptable.Mode.Network)
            nBaseBallBat.OnSwingBatRPC();
        else
        {
            SEManager.Instance.Play(SEPath.SWING_BAT);
            oneMoreTimeRoutine = StartCoroutine(OneMoreTime());
        }
    }

    void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.tag == "Ball")
        {
            isHit = true;
            SEManager.Instance.Play(SEPath.HIT_BALL);
            //StartCoroutine(PlayLowSE());
            if (data.mode == DataScriptable.Mode.Network)
            {
                nBaseBallBat.OnHitBallRPC();
            }
            else
            {
                SEManager.Instance.Play(SEPath.BAT_SE);
                SEManager.Instance.Play(SEPath.OGI_UTTA);
                transform.GetComponent<Collider>().enabled = false;
                if (oneMoreTimeRoutine != null)
                    StopCoroutine(oneMoreTimeRoutine);
                gameManager.OnHitBall();
            }
        }

    }

    public void OnResetBall()
    {
        if (oneMoreTimeRoutine != null)
            StopCoroutine(oneMoreTimeRoutine);

        if (!isSwing)
        {
            return;
        }

        this.GetComponent<Collider>().enabled = false;
        transform.DORotate(initRot.eulerAngles, 0.3f).SetEase(Ease.Linear)
            .OnComplete(() =>
            {
                this.GetComponent<Collider>().enabled = true;
                if (data.isUniVersion)
                {
                    FindObjectOfType<PlayerHuman>().RestartAnimation();
                    FindObjectOfType<Rope>().Return();
                    StartCoroutine(WaitAnimation());
                }
                else
                {
                    if(data.mode == DataScriptable.Mode.BarrierFree)
                        isMove = true;
                    isSwing = false;
                    isHit = false;
                    initBatStatus();
                }
            });
    }

    IEnumerator WaitAnimation()
    {
        initBatStatus();
        yield return new WaitForSeconds(0.75f);
        SEManager.Instance.Play(SEPath.KATI);
        isSwing = false;
        isHit = false;
    }

    IEnumerator OneMoreTime()
    {
        yield return new WaitForSeconds(0.5f);
        OnResetBall();
    }

    IEnumerator PlayLowSE()
    {
        SEManager.Instance.Play(SEPath.LOW50_HZ);
        //SEManager.Instance.FadeIn(SEPath.LOW50_HZ, 0.2f);
        yield return new WaitForSeconds(0.5f);
        //SEManager.Instance.Stop(SEPath.LOW50_HZ);
        SEManager.Instance.FadeOut(SEPath.LOW50_HZ, 0.2f);
    }

    private void initBatStatus()
    {
        transform.rotation = initRot;
        hingeSpring.targetPosition = -180;
        joint.spring = hingeSpring;
        rb.angularVelocity = Vector3.zero;
        rb.velocity = Vector3.zero;
        rb.freezeRotation = true;
    }

    //public IEnumerator SwingBatRoutine()
    //{
    //    System.Random random = new System.Random();
    //    var randomTimeNum = random.Next(350, 400);
    //    float randomTimeNumF = (float)randomTimeNum / 100;
    //    Debug.Log(randomTimeNumF);
    //    yield return new WaitForSeconds(randomTimeNumF);
    //    SwingBat();
    //}
}
