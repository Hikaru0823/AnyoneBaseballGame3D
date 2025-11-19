using DG.Tweening.Plugins.Core.PathCore;
using Fusion;
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Drawing;
using TMPro;
using UnityEngine;
using Fusion.Sockets;
using static PlayerRegister;

public class PlayerObject : NetworkBehaviour
{
    [SerializeField] private DataScriptable _data;
    public static PlayerObject Local { get; private set; }
    [Networked]
    public PlayerRef Ref { get; set; }
    [Networked]
    public byte Index { get; set; }
    [Networked]
    public byte TeamIndex { get; set; }

    [Networked]
    public string PlayerName { get; set; }

    [Networked]
    public bool isReady { get; set; } = false;

    [Networked]
    public PlayerRegister.TeamName TeamName { get; set; }

    [Networked]
    public PlayerRegister.PlayerMode PlayerMode { get; set; }

    [Networked]
    public bool isFirstPitcher { get; set; } = false;


    public bool isGameReady = false;
    private bool _isStart;

    private FusionLobbyManager _fusionLobbyManager;

    public void Server_Init(PlayerRef pRef, byte index, PlayerRegister.TeamName team, byte teamIndex)
    {
        Ref = pRef;
        Index = index;
        TeamName = team;
        TeamIndex = teamIndex;

        if(teamIndex == 0)
        {
            switch (team)
            {
                case PlayerRegister.TeamName.White:
                    PlayerMode = PlayerRegister.PlayerMode.Batter;
                    isFirstPitcher = true;
                    break;
                case PlayerRegister.TeamName.Red:
                    if(_data.netMode == DataScriptable.NetMode.Normal)
                    { 
                        PlayerMode = PlayerRegister.PlayerMode.Pitcher;
                    }
                    else
                        PlayerMode = PlayerRegister.PlayerMode.Waiting;
                    isFirstPitcher = true;
                    break;
                case PlayerRegister.TeamName.Observer:
                    PlayerMode = PlayerRegister.PlayerMode.Observer;
                    break;
            }
        }
        else
        {
            PlayerMode = PlayerRegister.PlayerMode.Waiting;
        }

        RPC_SetPlayerStatus(this);
    }

    public override void Spawned()
    {
        _fusionLobbyManager = FindObjectOfType<FusionLobbyManager>();
        if (Object.HasStateAuthority) //é©ï™ÇæÇ¡ÇΩÇÁ
        {
            SetPlayerName(_data.MyPlayerName);
            FindObjectOfType<PlayerRegister>().Server_AddMyself(Object.StateAuthority, this, _data.initTeamName);
        }
        else
        {
            FindObjectOfType<PlayerRegister>().Server_AddOthers(Runner, Object.StateAuthority, this, FindObjectOfType<PlayerSpawnerManager>().isElderPlayer);
        }
    }

    void SetPlayerName(string name)
    {
        PlayerName = name;
    }

    public override void Despawned(NetworkRunner runner, bool hasState)
    {
        if(!Object.HasStateAuthority)
        {
            PlayerRegister.Instance.Server_Remove(Object.StateAuthority, PlayerRegister.GetPlayer(Object.StateAuthority).Index);
            _fusionLobbyManager.RemovePlayerStatus(TeamIndex, TeamName); 
        }
    }

    [Rpc(RpcSources.StateAuthority, RpcTargets.All)]
    public void RPC_IsReadyChanged()
    {
        _fusionLobbyManager.SetReadyImage(TeamIndex, TeamName, isReady);
    }

    [Rpc(RpcSources.StateAuthority, RpcTargets.All)]
    public void RPC_SetPlayerStatus(PlayerObject plObj)
    {
        _fusionLobbyManager.SetPlayerStatus(plObj);
    }

    [Rpc(RpcSources.StateAuthority, RpcTargets.All)]
    public void RPC_RemovePlayerStatus(byte teamIndex, PlayerRegister.TeamName team)
    {
        _fusionLobbyManager.RemovePlayerStatus(teamIndex, team);
    }

    [Rpc(RpcSources.StateAuthority, RpcTargets.All)]
    public void RPC_SetPitcherImage()
    {
        _fusionLobbyManager.SetPitcherImage(TeamIndex, TeamName);
    }

    [Rpc(RpcSources.All, RpcTargets.All)]
    public void RPC_SetNamePlate()
    {
        FindObjectOfType<NetworkGameManager>().GeneratePlayerPlate(PlayerName, PlayerMode, Index);
    }

    [Rpc(RpcSources.StateAuthority, RpcTargets.All)]
    public void RPC_OnOutBatter(PlayerRegister.TeamName team, byte teamIndex,int outCount)
    {
        if (outCount == 3)
            FindObjectOfType<NetworkGameManager>().ChangeBatter(team, teamIndex, true);
        else
            FindObjectOfType<NetworkGameManager>().ChangeBatter(team, teamIndex, false);
    }

    [Rpc(RpcSources.All, RpcTargets.All)]
    public void RPC_SetChangePanel(string nextBatter, string nextPitcher, byte batterTextureIndex, byte pitcherTextureIndex)
    {
        RPC_SetNamePlate();
        FindObjectOfType<UIManager>().SetChangePanel(nextBatter, nextPitcher, _fusionLobbyManager.playerImages[batterTextureIndex], _fusionLobbyManager.playerImages[pitcherTextureIndex]);
    }

    [Rpc(RpcSources.All, RpcTargets.All)]
    public void RPC_SetPitcherIndex()
    {
        FindObjectOfType<NetworkGameManager>().SetPitcherIndex(TeamName, TeamIndex);
    }

    [Rpc(RpcSources.All, RpcTargets.All)]
    public void RPC_ObserverText(string text)
    {
        if(!Object.HasStateAuthority)
            FindObjectOfType<UIManager>().ObserverUI(true, text + "ëÄçÏíÜ");
        else
            FindObjectOfType<UIManager>().ObserverUI(false, "");
    }
}
