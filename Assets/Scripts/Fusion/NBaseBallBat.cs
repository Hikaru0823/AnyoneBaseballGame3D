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
using Fusion;
using System;
using KanKikuchi.AudioManager;

public class NBaseBallBat : NetworkBehaviour
{
    [SerializeField] private DataScriptable data;
    [SerializeField] private BaseBallBat bat;

    bool isSwing = false;
    bool isHit = false;
    bool isMove = false;
    
    NetworkGameManager networkGameManager;
    GameManager gameManager;

    float netTime = 0f;
    float uniNetTime = 0f;
    public float batSinNum;

    public override void Spawned()
    {
        //ç≈èâÇ…éÊìæ
        networkGameManager = GameObject.FindObjectOfType<NetworkGameManager>();
        gameManager = GameObject.FindObjectOfType<GameManager>();

        if(data.netMode == DataScriptable.NetMode.BarrierFree)
            isMove = true;
    }

    public override void FixedUpdateNetwork()
    {
        //à íuÇÕïœÇÌÇÁÇ»Ç¢ÇÊÇ§Ç…
        //transform.position = initPos;

        if (isSwing && !isHit)
        { 
            netTime += Runner.DeltaTime; 
            if(netTime > 1)
            {
                networkGameManager.ReSpawnBat();
                Runner.Despawn(GetComponent<NetworkObject>());
                netTime = 0;
            }
        }

        if (isMove)
        {
            uniNetTime += Runner.DeltaTime;
            batSinNum = Mathf.Sin(uniNetTime);
            bat.joint.connectedAnchor = bat.initPos + Vector3.left * 2.2f + Vector3.right * 8 * batSinNum;
        }
    }


    [Rpc(RpcSources.All, RpcTargets.All)]
    public void OnSwingBatRPC()
    {
        SEManager.Instance.Play(SEPath.SWING_BAT);
        FindObjectOfType<NBall>().Cheat_RestartBall();
        isSwing = true;
        isMove = false;
    }

    [Rpc(RpcSources.All, RpcTargets.All)]
    public void OnHitBallRPC()
    {
        transform.GetComponent<Collider>().enabled = false;
        SEManager.Instance.Play(SEPath.BAT_SE);
        SEManager.Instance.Play(SEPath.OGI_UTTA);
        gameManager.OnHitBall();
        isHit = true; 
    }

    
    [Rpc(RpcSources.All, RpcTargets.All)]
    public void DeSpawnRPC()
    {
        Runner.Despawn(GetComponent<NetworkObject>());
    }

    [Rpc(RpcSources.All, RpcTargets.All)]
    public void ChangeIsThrewRPC()
    {
        GetComponent<BaseBallBat>().isThrew = true;
    }
}
