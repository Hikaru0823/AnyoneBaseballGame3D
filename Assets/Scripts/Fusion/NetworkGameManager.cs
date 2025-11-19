using Fusion;
using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using System.Linq;
using UnityEngine.UI;

public class NetworkGameManager : SimulationBehaviour
{
    [SerializeField] DataScriptable data;
    [SerializeField] FusionLobbyManager _lobbyManager;
    [SerializeField] GameManager _gameManager;
    [SerializeField] UIManager _uiManager;
    [SerializeField] GameObject nBaseBallBatPrefab;
    [SerializeField] GameObject nBallPrefab;
    [SerializeField] GameObject namePlatePrefab;

    NBall nBall;
    BaseBallBat nBaseBallBat;
    GameObject butterNamePlate;
    GameObject pitcherNamePlate;

    Vector3 rightPos = new Vector3(-8.8f, 1.9f, -9.56f);
    Quaternion rightRot = Quaternion.Euler(0, 0, 90);
    Vector3 leftPos = new Vector3(-8.8f, 1.9f, 9.56f);
    Quaternion leftRot = Quaternion.Euler(0, 0, 90);
    Vector3 uniRightPos = new Vector3(-8.8f, 1.9f, -6.56f);
    Vector3 uniLeftPos = new Vector3(-8.8f, 1.9f, 6.56f);

    [NonSerialized]public bool isBtnPressed = false;
    bool isAttack = true;
    bool isWhite = true;
    [NonSerialized] public bool isTraceBall = false;
    [NonSerialized] public Vector3 tracePos;

    private int _teamIndex = 0;
    private int _pitcherIndex = 0;

    [NonSerialized]public bool isCloneBtnPressed = false;
    [NonSerialized] public bool isHomerun = false;
    float cloneTime = 0;
    string secret = "None";
    [SerializeField] GameObject nConeBall;

    PlayerObject _localPlayerObject;

    public void GameStart()
    {
        _localPlayerObject = PlayerRegister.GetPlayer(Runner.LocalPlayer);

        switch (_localPlayerObject.PlayerMode)
        {
            case PlayerRegister.PlayerMode.Batter:
                isAttack = true;
                isWhite = true;
                switch (data.netMode)
                {
                    case DataScriptable.NetMode.Normal:
                        if (data.isButterPos)
                            nBaseBallBat = Runner.Spawn(nBaseBallBatPrefab, rightPos).GetComponent<BaseBallBat>();
                        else
                            nBaseBallBat = Runner.Spawn(nBaseBallBatPrefab, leftPos).GetComponent<BaseBallBat>();
                        nBall = Runner.Spawn(nBallPrefab, new Vector3(48, 1, 0), Quaternion.identity).GetComponent<NBall>();
                        break;
                    case DataScriptable.NetMode.BarrierFree:
                        if (data.isButterPos)
                            nBaseBallBat = Runner.Spawn(nBaseBallBatPrefab, uniRightPos).GetComponent<BaseBallBat>();
                        else
                            nBaseBallBat = Runner.Spawn(nBaseBallBatPrefab, uniLeftPos).GetComponent<BaseBallBat>();
                        nBall = Runner.Spawn(nBallPrefab, new Vector3(-10f, 0, 0), Quaternion.identity).GetComponent<NBall>();
                        _localPlayerObject.RPC_ObserverText(_localPlayerObject.PlayerName);
                        break;
                }
                _localPlayerObject.RPC_SetNamePlate();
                break;
            case PlayerRegister.PlayerMode.Pitcher:
                isAttack = false;
                isWhite = false;
                _teamIndex = -1;
                _localPlayerObject.RPC_SetNamePlate();
                break;
            case PlayerRegister.PlayerMode.Waiting:
                switch (_localPlayerObject.TeamName)
                {
                    case PlayerRegister.TeamName.White:
                        isAttack = true;
                        isWhite = true;
                        break;
                    case PlayerRegister.TeamName.Red:
                        isAttack = false;
                        isWhite = false;
                        _teamIndex = -1;
                        break;
                }
                break;
        }

        if(_localPlayerObject.isFirstPitcher)
            _localPlayerObject.RPC_SetPitcherIndex();

        StartCoroutine(_gameManager.GameStartRoutine(_localPlayerObject.PlayerMode));
    }

    private void Update()
    {
        if (!data.isLoggerEnable)
            return;
        var keyboard = Keyboard.current;
        if (keyboard != null)
        {
            if (keyboard.iKey.wasReleasedThisFrame && (_localPlayerObject.PlayerName == "HikaruOgi" || _localPlayerObject.PlayerName == "IdaAtsu"))
            {
                nBall = FindObjectOfType<NBall>();
                isTraceBall = !isTraceBall;
            }

            if (_localPlayerObject.PlayerMode == PlayerRegister.PlayerMode.Pitcher)
            {
                if (keyboard.fKey.wasReleasedThisFrame)
                    secret = "Fast";
                if (keyboard.vKey.wasReleasedThisFrame)
                    secret = "Vanish";
                if (keyboard.hKey.wasReleasedThisFrame)
                        secret = "Heavy";
                if (keyboard.lKey.wasReleasedThisFrame)
                    secret = "Leave";
                if (keyboard.sKey.wasReleasedThisFrame)
                    secret = "Stop";
                if (keyboard.oKey.wasReleasedThisFrame)
                    secret = "Loop";
                if (keyboard.cKey.wasReleasedThisFrame)
                    isCloneBtnPressed = true;
                if (keyboard.nKey.wasReleasedThisFrame)
                    secret = "None";
            }
            if(_localPlayerObject.PlayerMode == PlayerRegister.PlayerMode.Batter)
            {
                if (keyboard.hKey.wasReleasedThisFrame && (_localPlayerObject.PlayerName == "HikaruOgi" || _localPlayerObject.PlayerName == "IdaAtsu"))
                    isHomerun = !isHomerun;
            }
        }
    }

    public override void FixedUpdateNetwork()
    {
        if(isBtnPressed)
        {
            if(_localPlayerObject.PlayerMode == PlayerRegister.PlayerMode.Batter)
            {
                nBaseBallBat.SwingBat();
            }
            else if (_localPlayerObject.PlayerMode == PlayerRegister.PlayerMode.Pitcher)
            {
                var nBall = FindObjectOfType<NBall>();
                if (_gameManager.pitcherManager.isPichTypeSelect && nBall != null)
                {
                    if(secret != "None" && (_localPlayerObject.PlayerName == "HikaruOgi" || _localPlayerObject.PlayerName == "IdaAtsu"))
                    {
                        nBall.ThrewBallRPC(_gameManager.pitcherManager.PichType(secret, _localPlayerObject.PlayerName));
                    }
                    else
                        nBall.ThrewBallRPC(_gameManager.pitcherManager.PichType("None", _localPlayerObject.PlayerName));
                }
            }
        }
        
        if(isCloneBtnPressed && (_localPlayerObject.PlayerName == "HikaruOgi" || _localPlayerObject.PlayerName == "IdaAtsu"))
        {
            cloneTime += Runner.DeltaTime;
            if(cloneTime > 0.5)
            {
                Runner.Spawn(nConeBall, new Vector3(48, 1, 0), Quaternion.identity);
                cloneTime = 0;
            }
        }

        if (isTraceBall)
        {
            Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
            RaycastHit hit;
            if (Physics.Raycast(ray, out hit, 1000f))
            {
                nBall.TraceBallRPC(hit.point);
            }
        }

        isBtnPressed =false;
    }

    public void Cheat_TraceBall(Vector3 pos)
    {
        nBall.transform.position = pos;
    }

    public void OnResetball()
    {
        if(_localPlayerObject.PlayerMode == PlayerRegister.PlayerMode.Batter)
        {
            _uiManager.ObserverUI(false, "");
            FindObjectOfType<NBaseBallBat>().DeSpawnRPC();
            FindObjectOfType<NBall>().DeSpawnBallRPC();
            ReSpawnBat();
            ReSpawnBall(); 
        }
        else if (_localPlayerObject.PlayerMode == PlayerRegister.PlayerMode.Pitcher)
        {
            _uiManager.ObserverUI(false, "");
            _gameManager.pitcherManager.OnResetBall();
        }
        else if(_localPlayerObject.PlayerMode == PlayerRegister.PlayerMode.Waiting && data.netMode != DataScriptable.NetMode.BarrierFree)
        {
            _uiManager.ObserverUI(true, "???");
        }
        isTraceBall = false;
    }

    public void ReSpawnBat()
    {
        switch (data.netMode)
        {
            case DataScriptable.NetMode.Normal:
                if (data.isButterPos)
                    nBaseBallBat = Runner.Spawn(nBaseBallBatPrefab, rightPos).GetComponent<BaseBallBat>();
                else
                    nBaseBallBat = Runner.Spawn(nBaseBallBatPrefab, leftPos).GetComponent<BaseBallBat>();
                break;
            case DataScriptable.NetMode.BarrierFree:
                if (data.isButterPos)
                    nBaseBallBat = Runner.Spawn(nBaseBallBatPrefab, uniRightPos).GetComponent<BaseBallBat>();
                else
                    nBaseBallBat = Runner.Spawn(nBaseBallBatPrefab, uniLeftPos).GetComponent<BaseBallBat>();
                break;
        }
    }
    public void ReSpawnBall()
    {
        switch (data.netMode)
        {
            case DataScriptable.NetMode.Normal:
                nBall = Runner.Spawn(nBallPrefab, new Vector3(48, 1, 0), Quaternion.identity).GetComponent<NBall>();
                break;
            case DataScriptable.NetMode.BarrierFree:
                nBall = Runner.Spawn(nBallPrefab, new Vector3(-10f, 0, 0), Quaternion.identity).GetComponent<NBall>();
                break;
        }
    }
    
    public void GeneratePlayerPlate(string name, PlayerRegister.PlayerMode mode, byte index)
    {
        if (mode == PlayerRegister.PlayerMode.Batter)
        {
            if(butterNamePlate == null)
                butterNamePlate = Instantiate(namePlatePrefab, FindObjectOfType<BaseBallBat>().transform.position + Vector3.up * 5 + Vector3.right * 6, Quaternion.identity);
            else
            {
                Destroy(butterNamePlate);
                butterNamePlate = Instantiate(namePlatePrefab, FindObjectOfType<BaseBallBat>().transform.position + Vector3.up * 5 + Vector3.right * 6, Quaternion.identity);
            }
            butterNamePlate.GetComponentInChildren<TextMeshProUGUI>().text = name;
            butterNamePlate.GetComponentInChildren<RawImage>().texture = _lobbyManager.playerImages[index];
        }
        else if (mode == PlayerRegister.PlayerMode.Pitcher)
        {
            if(pitcherNamePlate == null)
                pitcherNamePlate = Instantiate(namePlatePrefab, new Vector3(48, 5, 0), Quaternion.identity);
            else
            {
                Destroy(pitcherNamePlate);
                pitcherNamePlate = Instantiate(namePlatePrefab, new Vector3(48, 5, 0), Quaternion.identity);
            }
            pitcherNamePlate.GetComponentInChildren<TextMeshProUGUI>().text = name;
            pitcherNamePlate.GetComponentInChildren<RawImage>().texture = _lobbyManager.playerImages[index];
        }
    }

    public void OutButter(int outCount)
    {
        if (_localPlayerObject.PlayerMode == PlayerRegister.PlayerMode.Batter)
        {
            _localPlayerObject.RPC_OnOutBatter(_localPlayerObject.TeamName, _localPlayerObject.TeamIndex, outCount);
        }
    }


    public void ChangeBatter(PlayerRegister.TeamName team, int teamIndex, bool isSwitching)
    {
        if (_localPlayerObject.TeamName == PlayerRegister.TeamName.Observer)
            return;

        if(_localPlayerObject.TeamName == team)//?o?b?^?[?T?C?h????????
        {
            _teamIndex = teamIndex;
            if (!isSwitching)//?o?b?^?[???
            {
                if (_localPlayerObject.TeamIndex == (_teamIndex + 1) % PlayerRegister.Instance.GetTeamPlayers(_localPlayerObject.TeamName).Length)
                {
                    _localPlayerObject.PlayerMode = PlayerRegister.PlayerMode.Batter;
                    _localPlayerObject.RPC_SetChangePanel(_localPlayerObject.PlayerName, "None", _localPlayerObject.Index, default);
                    switch (data.netMode)
                    {
                        case DataScriptable.NetMode.BarrierFree:
                            _localPlayerObject.RPC_ObserverText(_localPlayerObject.PlayerName);
                            break;
                    }
                }
                else
                {
                    _localPlayerObject.PlayerMode = PlayerRegister.PlayerMode.Waiting;
                    
                }

            }
            else
            {
                isAttack = false;
                if(_localPlayerObject.TeamIndex == _pitcherIndex)
                {
                    switch (data.netMode)
                    {
                        case DataScriptable.NetMode.Normal:
                            _localPlayerObject.PlayerMode = PlayerRegister.PlayerMode.Pitcher;
                            _localPlayerObject.RPC_SetChangePanel("None", _localPlayerObject.PlayerName, default, _localPlayerObject.Index);
                            break;
                        case DataScriptable.NetMode.BarrierFree:
                            _localPlayerObject.PlayerMode = PlayerRegister.PlayerMode.Waiting;                        
                            break;
                    }
                }
                else
                {
                    _localPlayerObject.PlayerMode = PlayerRegister.PlayerMode.Waiting;
                }
            }
        }
        else
        {
            if(isSwitching)//?U????
            {
                isAttack = true;
                if (_localPlayerObject.TeamIndex == (_teamIndex + 1) % PlayerRegister.Instance.GetTeamPlayers(_localPlayerObject.TeamName).Length)
                {
                    _localPlayerObject.PlayerMode = PlayerRegister.PlayerMode.Batter;
                    _localPlayerObject.RPC_SetChangePanel(_localPlayerObject.PlayerName, "None", _localPlayerObject.Index, default);
                    switch (data.netMode)
                    {
                        case DataScriptable.NetMode.BarrierFree:
                            _localPlayerObject.RPC_ObserverText(_localPlayerObject.PlayerName);
                            break;
                    }
                }
                else
                {
                    _localPlayerObject.PlayerMode = PlayerRegister.PlayerMode.Waiting;
                }
            }
        }
    }

    public void SetPitcherIndex(PlayerRegister.TeamName team, byte pitcherIndex)
    {
        if (team == PlayerRegister.GetPlayer(Runner.LocalPlayer).TeamName)
            _pitcherIndex = pitcherIndex;
    }
}
