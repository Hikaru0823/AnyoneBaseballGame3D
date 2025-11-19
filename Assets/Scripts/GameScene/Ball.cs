using KanKikuchi.AudioManager;
using ScriptableEvent;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Ball : MonoBehaviour
{
    [SerializeField] private TrailRenderer trailRenderer;
    [SerializeField] private DataScriptable data;

    [NonSerialized] public Vector3 indicatorRot;
    Vector3 homerunFloorPos = new(229.2f, 0, 0.5f);
    private float time = 0;
    private float destroyTime = 0;
    private bool isHit = false;
    private Rigidbody rigidbody;
    private ScoreDirector scoreDirector;
    private SoundsDirector soundsDirector;
    private PitchManager rotateBoard;
    private GameObject indicator;

    public GameEvent catchBall;
    [NonSerialized] public bool isStrike = true;
    [NonSerialized] public bool isLeft = true;


    private void Start()
    {
        rigidbody = this.transform.GetComponent<Rigidbody>();
        scoreDirector = GameObject.FindObjectOfType<ScoreDirector>();
        soundsDirector = GameObject.FindObjectOfType<SoundsDirector>();
        rotateBoard = GameObject.FindObjectOfType<PitchManager>();
        indicator = GameObject.Find("Indicator");
        if(data.isUniVersion)
            trailRenderer.enabled = false;
    }

    private void FixedUpdate()
    {
    
        if (!isStrike && !isHit)
        {
            if(isLeft)
                rigidbody.velocity += Vector3.forward * Time.deltaTime * 10;
            else
                rigidbody.velocity -= Vector3.forward * Time.deltaTime * 10;
        }
    }

    private void Update()
    {
        if (isHit && time == 0 && rigidbody.velocity.magnitude < 15)
        {
            destroyTime += Time.deltaTime;
            if (destroyTime > 1)
            {
                isHit = false;
                if(data.isUniVersion)
                    scoreDirector.SetScore(ScoreDirector.Judge.Out);
                else
                    scoreDirector.SetScore(ScoreDirector.Judge.Hit);
                Destroy(gameObject);
            }
        }
    }

    void OnCollisionEnter(Collision collision)
    {
        if(isHit)
            SEManager.Instance.Play(SEPath.HIT_BALL);
        if (collision.gameObject.tag == "BaseBallBat")
        {
            System.Random random = new System.Random();
            switch (data.mode)
            {
                case DataScriptable.Mode.BarrierFree:
                    this.transform.parent = null;
                    rigidbody.velocity = Vector3.zero;
                    rigidbody.AddForce(new Vector3(1, 0, -collision.gameObject.GetComponent<BaseBallBat>().batSinNum) * 80, ForceMode.Impulse);
                    break;
                case DataScriptable.Mode.Evaluation:
                    rigidbody.velocity = Vector3.zero;
                    rigidbody.AddForce(indicatorRot, ForceMode.Impulse);
                    break;
                default:
                    this.transform.parent = null;
                    //rigidbody.velocity += new Vector3(random.Next(-50, 50), 0, random.Next(-50, 50)).normalized * 10;
                    Debug.Log(rigidbody.velocity.magnitude);
                    break;
            }
            trailRenderer.enabled = true;
            isHit = true;
        }
        if(collision.gameObject.tag == "Catcher")
        {
            Debug.Log(FindObjectOfType<BaseBallBat>().isSwingThrewing);
            if(isStrike || FindObjectOfType<BaseBallBat>().isSwingThrewing)
            { 
                if(isHit)
                    scoreDirector.SetScore(ScoreDirector.Judge.Out);
                else
                    scoreDirector.SetScore(ScoreDirector.Judge.Strike); 
            }
            else
                scoreDirector.SetScore(ScoreDirector.Judge.Ball);
            SEManager.Instance.Play(SEPath.CATCH_BALL);
            FindObjectOfType<GameManager>().OnCatchBall();
            Destroy(gameObject);
        }
        if (collision.gameObject.tag == "Out")
        {
            scoreDirector.SetScore(ScoreDirector.Judge.Out);
            Destroy(gameObject);
        }
    }

    private void OnTriggerStay(Collider other)
    {
        if (other.gameObject.tag == "PointFloor")
        {
            time += Time.deltaTime;
            if (time > 1.5)
            {
                other.transform.GetComponent<PointFloor>().AddCount();
                Destroy(gameObject);
            }
        }
        if (other.gameObject.tag == "FaulZone")
        {
            time += Time.deltaTime;
            if (time > 1.5)
            {
                scoreDirector.SetScore(ScoreDirector.Judge.Faul);
                Destroy(gameObject);
            }
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.tag == "PointFloor")
        {
            rigidbody.velocity = rigidbody.velocity * 0.1f;
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.gameObject.tag == "PointFloor")
            time = 0;
    }

    //private IEnumerator Delay()
    //{
    //    yield return new WaitForSeconds(0.1f);
    //    FindObjectOfType<GameManager>().ballCount++;
    //    FindObjectOfType<GameManager>().ballCSVData.Add(new string[] { FindObjectOfType<GameManager>().ballCount.ToString(), rigidbody.velocity.x.ToString(), rigidbody.velocity.z.ToString() });
    //    Debug.Log(rigidbody.velocity.x.ToString() + ", " + rigidbody.velocity.z.ToString());
    //}
}
