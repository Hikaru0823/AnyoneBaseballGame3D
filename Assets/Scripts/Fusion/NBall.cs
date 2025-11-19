using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Fusion;
using Unity.VisualScripting;
using System;
using KanKikuchi.AudioManager;

public class NBall : NetworkBehaviour
{
    [SerializeField] private DataScriptable _data;
    Vector3 homerunFloorPos = new(229.2f, 0, 0.5f);

    bool isButterRight = true;

    bool isHit = false;
    bool isStrike = true;

    bool isReset = false;
    bool isStay = false;

    bool isStop = false;
    bool isLeave = false;
    bool isTrace = false;

    float time = 0;
    float destroyTime = 0;
    float compDestroyTime = 0;

    NetworkGameManager networkGameManager;
    ScoreDirector scoreDirector;
    new Rigidbody rigidbody;

    public override void Spawned()
    {
        networkGameManager = GameObject.FindObjectOfType<NetworkGameManager>();
        scoreDirector = GameObject.FindObjectOfType<ScoreDirector>();
        rigidbody = GetComponent<Rigidbody>();
    }

    public override void FixedUpdateNetwork()
    {
        if (isReset)
            return;

        if (isHit)
        {
            compDestroyTime += Runner.DeltaTime;
            if(compDestroyTime > 10)
            {
                isHit = false;
                OnResetBallRPC(ScoreDirector.Judge.Hit);
            }
        }

        if (isHit && time == 0 && rigidbody.velocity.magnitude < 15)
        {
            destroyTime += Runner.DeltaTime;
            if (destroyTime > 1)
            {
                isHit = false;
                OnResetBallRPC(ScoreDirector.Judge.Hit);
            }
        }

        if(isStay)
        {
            time += Runner.DeltaTime;
        }

        if(!isStrike && !isHit)
        {
            if(isButterRight)
                rigidbody.velocity -= Vector3.forward * Runner.DeltaTime * 10;
            else
                rigidbody.velocity += Vector3.forward * Runner.DeltaTime * 10;
        }
    }

    public void OnCollisionEnter(Collision collision)
    {
        if (isHit)
            OnhitBallRPC();

        if (collision.gameObject.tag == "BaseBallBat")
        {
            if (isLeave)
                Cheat_LeavePlayer();

            if (networkGameManager.isHomerun)
            {
                var xzVector = (homerunFloorPos - transform.position).normalized;
                rigidbody.velocity = Vector3.zero;
                rigidbody.angularVelocity = Vector3.zero;
                rigidbody.velocity = (xzVector + Vector3.up).normalized * (float)Math.Sqrt(Vector3.Distance(homerunFloorPos, transform.position) * 9.81f) * 1.8f;
            }
            else
            {
                System.Random random = new System.Random();
                switch (_data.netMode)
                {
                    case DataScriptable.NetMode.Normal:
                        rigidbody.velocity += new Vector3(random.Next(-50, 50), 0, random.Next(-50, 50)).normalized * 10;
                        break;
                    case DataScriptable.NetMode.BarrierFree:
                        rigidbody.velocity = Vector3.zero;
                        rigidbody.AddForce(new Vector3(1, 0, -collision.gameObject.GetComponent<NBaseBallBat>().batSinNum) * 80, ForceMode.Impulse);
                        break;
                }
            }
            isHit = true;
            isStop = false;
            GetComponent<TrailRenderer>().GetComponent<TrailRenderer>().enabled = true;
        }
        if (collision.gameObject.tag == "Catcher")
        {
            if (isStrike || FindObjectOfType<BaseBallBat>().isSwingThrewing)
                OnResetBallRPC(ScoreDirector.Judge.Strike);
            else
                OnResetBallRPC(ScoreDirector.Judge.Ball);
            FindObjectOfType<GameManager>().OnCatchBall();
        }
        if (collision.gameObject.tag == "Out")
        {
            OnResetBallRPC(ScoreDirector.Judge.Out);
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.tag == "PointFloor")
        {
            rigidbody.velocity = rigidbody.velocity * 0.1f;
        }
        if (other.gameObject.tag == "StopZone" && isStop)
        {
            rigidbody.velocity = Vector3.zero;
            rigidbody.angularVelocity = Vector3.zero;
        }
    }
    private void OnTriggerStay(Collider other)
    {
        if (isReset)
            return;

        if (other.gameObject.tag == "PointFloor")
        {
            isStay = true;
            if (time > 1.5)
            {
                isStay = false;
                switch (other.gameObject.GetComponent<PointFloor>().thisPoint)
                {
                    case 0:
                        OnResetBallRPC(ScoreDirector.Judge.Out);
                        break;
                    case 1:
                        OnResetBallRPC(ScoreDirector.Judge.Hit);
                        break;
                    case 2:
                        OnResetBallRPC(ScoreDirector.Judge.TwoBH);
                        break;
                    case 3:
                        OnResetBallRPC(ScoreDirector.Judge.ThreeBH);
                        break;
                    case 4:
                        OnResetBallRPC(ScoreDirector.Judge.HomeRun);
                        break;
                }
            }
        }
        if (other.gameObject.tag == "FaulZone")
        {
            time += Runner.DeltaTime;
            if (time > 1.5)
            {
                isStay = false;
                OnResetBallRPC(ScoreDirector.Judge.Faul);
            }
        }
    }
    private void OnTriggerExit(Collider other)
    {
        if (other.gameObject.tag == "PointFloor")
            time = 0;
    }

    [Rpc(RpcSources.All, RpcTargets.StateAuthority)]
    public void TraceBallRPC(Vector3 pos)
    {
        networkGameManager.Cheat_TraceBall(pos);
    }

    [Rpc(RpcSources.All, RpcTargets.StateAuthority)]
    public void ThrewBallRPC(string pichType)
    {
        Debug.Log(pichType);
        SEManager.Instance.Play(SEPath.THREW_BALL);
        SEManager.Instance.Play(SEPath.OGI_THREW);

        switch (pichType)
        {
            case "Straight":
                isStrike = true;
                GetComponent<Rigidbody>().AddForce(Vector3.left * 80, ForceMode.Impulse);
                break;
            case "Curve":
                if(FindObjectOfType<BaseBallBat>().transform.position.z > 0)
                    isButterRight = true;
                else
                    isButterRight= false;
                GetComponent<Rigidbody>().AddForce(Vector3.left * 60, ForceMode.Impulse);
                isStrike = false;
                break;
            case "Slow":
                GetComponent<Rigidbody>().AddForce(Vector3.left * 50, ForceMode.Impulse);
                break;
            case "Fast":
                isStrike = true;
                GetComponent<Rigidbody>().AddForce(Vector3.left * 1000, ForceMode.Impulse);
                break;
            case "Vanish":
                isStrike = true;
                GetComponent<TrailRenderer>().GetComponent<TrailRenderer>().enabled = false;
                GetComponent<MeshRenderer>().enabled = false;
                GetComponent<Rigidbody>().AddForce(Vector3.left * 70, ForceMode.Impulse);
                break;
            case "Heavy":
                isStrike = true;
                GetComponent<Rigidbody>().mass = 100;
                GetComponent<Rigidbody>().AddForce(Vector3.left * 7000, ForceMode.Impulse);
                break;
            case "Leave":
                isStrike = true;
                isLeave = true;
                GetComponent<Rigidbody>().AddForce(Vector3.left * 70, ForceMode.Impulse);
                break;
            case "Stop":
                isStrike = true;
                isStop = true;
                GetComponent<Rigidbody>().AddForce(Vector3.left * 70, ForceMode.Impulse);
                break;
            case "Loop":
                isStrike = true;
                GetComponent<Rigidbody>().AddForce(new Vector3(-60, 15, 0), ForceMode.Impulse);
                break;
            default:
                break;
        }
    }

    [Rpc(RpcSources.All, RpcTargets.All)]
    public void OnhitBallRPC()
    {
        SEManager.Instance.Play(SEPath.HIT_BALL);
    }

    [Rpc(RpcSources.All, RpcTargets.All)]
    public void OnResetBallRPC(ScoreDirector.Judge judge)
    {
        if (isReset)
            return;
        switch (judge)
        {
            case ScoreDirector.Judge.Strike: case ScoreDirector.Judge.Ball:
                SEManager.Instance.Play(SEPath.CATCH_BALL);
                break;

        }

        networkGameManager.isCloneBtnPressed = false;
        rigidbody.velocity = Vector3.zero;
        //GetComponent<Collider>().enabled = false;
        scoreDirector.SetScore(judge);
        isReset = true;
    }

    [Rpc(RpcSources.All, RpcTargets.All)]
    public void DeSpawnBallRPC()
    {
        Runner.Despawn(GetComponent<NetworkObject>());
    }
    public void Cheat_LeavePlayer()
    {
        FindObjectOfType<GameManager>().WaccaPlay();
        isLeave = false;
    }

    public void Cheat_RestartBall()
    {
        if (!isStop)
        {
            return;
        }
        GetComponent<Rigidbody>().AddForce(Vector3.left * 40, ForceMode.Impulse);
    }
}
