using Fusion;
using Fusion.Sockets;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Reflection;
using Unity.VisualScripting;
using UnityEngine;
using static Fusion.NetworkObjectBaker.TransformPath;

public class PlayerRegister : SimulationBehaviour, INetworkRunnerCallbacks
{
    public enum PlayerMode
    {
        Batter, Pitcher, Waiting, Observer
    }

    public enum TeamName
    {
        White, Red, Observer
    }

    public Dictionary<TeamName, int> capacityByTeam = new Dictionary<TeamName, int>()
    {
        [TeamName.White] = 5, [TeamName.Red] = 5, [TeamName.Observer] = 10,
    };

    public const byte CAPACITY = 20;
    public static PlayerRegister Instance { get; private set; }

    public Dictionary<PlayerRef, PlayerObject> ObjectByRef = new Dictionary<PlayerRef, PlayerObject>();
    public Dictionary<byte, PlayerObject> ObjectByIndex = new Dictionary<byte, PlayerObject>();

    private bool _isGameStart = false;

    void Awake()
    {
        Instance = this;
    }

    public override void FixedUpdateNetwork()
    {
        if (Instance.GetTeamPlayers(TeamName.White).Length < 1 || Instance.GetTeamPlayers(TeamName.Red).Length < 1 || _isGameStart)
            return;

        bool areAllReady = true;
        foreach(var player in Instance.ObjectByRef)
        {
            if (player.Value.TeamName == TeamName.Observer)
                continue;

            if(!player.Value.isReady)
            {
                areAllReady = false;
                break;
            }
        }

        if(areAllReady)
        {
            GetComponent<FusionLobbyManager>().GameStart();
            _isGameStart = true;
        }
    }

    //プレイヤーのインデックスをここで判別する。
    bool GetAvailable(TeamName teamName, out byte index,out byte teamIndex)
    {
        if (Instance.ObjectByRef.Count == 0)
        {
            index = 0;
            teamIndex = 0;
            return true;
        }
        else if (Instance.ObjectByRef.Count == CAPACITY)
        {
            index = default;
            teamIndex = default;
            return false;
        }

        index = GetPlayerIndex(Instance.ObjectByRef.OrderBy(kvp => kvp.Value.Index).Select(kvp => kvp.Value.Index).ToArray());
        teamIndex = GetPlayerIndex(GetTeamPlayers(teamName).OrderBy(kvp => Instance.ObjectByRef[kvp].TeamIndex).Select(kvp => Instance.ObjectByRef[kvp].TeamIndex).ToArray());
        return true;
    }

    private byte GetPlayerIndex(byte[] indices)
    {
        if(indices.Length == 0)
            return 0;

        if (indices[0] == 1) //一番小さいインデックスが１の時
            return 0;

        for (int i = 0; i < indices.Length - 1; i++)
        {
            if (indices[i + 1] > indices[i] + 1) //インデックスに間が空いていたらそこに入れる
            {
                return (byte)(indices[i] + 1);
            }
        }
        return (byte)(indices[indices.Length - 1] + 1); //最後尾に入れる
    }

    /// <summary>
    /// 自分を登録する
    /// </summary>
    public void Server_AddMyself(PlayerRef pRef, PlayerObject pObj, TeamName teamName)
    {
        if (GetAvailable(teamName, out byte index, out byte teamIndex))
        {
            //自分を辞書に登録
            Instance.ObjectByRef.Add(pRef, pObj);
            Instance.ObjectByIndex.Add(index, pObj);
            pObj.Server_Init(pRef, index, teamName, teamIndex);
        }
        else
        {
            Debug.LogWarning($"Unable to register player {pRef}", pObj);
        }
    }

    /// <summary>
    /// 相手を登録する
    /// </summary>
    public void Server_AddOthers(NetworkRunner runner, PlayerRef pRef, PlayerObject pObj, bool isElderPlayer)
    {
        //相手を辞書に登録
        Instance.ObjectByRef.Add(pRef, pObj);
        Instance.ObjectByIndex.Add(pObj.Index, pObj);

        //相手の情報をルーム内へ反映
        GetComponent<FusionLobbyManager>().SetPlayerStatus(pObj);

        //相手を全員登録し終わったときに自分がスポーンしていなかったら、自分をスポーンさせる
        //後から自分が入ってきた時に自分のインデックスを正確に決定するため
        if (Instance.ObjectByRef.Count == runner.SessionInfo.PlayerCount - 1 && !isElderPlayer)
            GetComponent<PlayerSpawnerManager>().SpawnPlayer();
    }

    public static bool HasPlayer(PlayerRef pRef)
    {
        return Instance.ObjectByRef.ContainsKey(pRef);
    }

    public static bool HasPlayerByIndex(byte index)
    {
        return Instance.ObjectByIndex.ContainsKey(index);
    }

    /// <summary>
    /// 特定のTeamのプレイヤー一覧を参照する
    /// </summary>
    public PlayerRef[] GetTeamPlayers(TeamName team)
    {
        List<PlayerRef> refsList = new();
        foreach (var pair in Instance.ObjectByRef)
        {
            if (pair.Value.TeamName == team)
                refsList.Add(pair.Key);
        }
        return refsList.ToArray();
    }

    /// <summary>
    /// 特定のPlayerObjectを参照する
    /// </summary>
    public static PlayerObject GetPlayer(PlayerRef pRef)
    {
        if (HasPlayer(pRef))
            return Instance.ObjectByRef[pRef];
        return null;
    }

    /// <summary>
    /// 特定のPlayerObjectをインデックスから参照する
    /// </summary>
    public static PlayerObject GetPlayerByIndex(byte index)
    {
        if (HasPlayerByIndex(index))
            return Instance.ObjectByIndex[index];
        return null;
    }

    /// <summary>
    /// セッションのCustomPropertiesを値渡しする
    /// </summary>
    public Dictionary<string, SessionProperty> GetProperties(ReadOnlyDictionary<string, SessionProperty> value)
    {
        var customProps = new Dictionary<string, SessionProperty>();
        foreach (var keyPair in value)
            customProps.Add(keyPair.Key, keyPair.Value);
        return customProps;
    }

    public void Server_Remove(PlayerRef pRef, byte index)
    {
        Instance.ObjectByIndex.Remove(index);
        Instance.ObjectByRef.Remove(pRef);
    }

    public void Server_Reset()
    {
        Instance.ObjectByIndex.Clear();
        Instance.ObjectByRef.Clear();
    }

    void INetworkRunnerCallbacks.OnPlayerLeft(NetworkRunner runner, PlayerRef player)
    {
        //Server_Remove(player);
        GetComponent<FusionLobbyManager>().UpdateTeamPlayerCountProps();
    }

    #region INetworkRunnerCallbacks
    void INetworkRunnerCallbacks.OnPlayerJoined(NetworkRunner runner, PlayerRef player) { }
    void INetworkRunnerCallbacks.OnInput(NetworkRunner runner, NetworkInput input) { }
    void INetworkRunnerCallbacks.OnInputMissing(NetworkRunner runner, PlayerRef player, NetworkInput input) { }
    void INetworkRunnerCallbacks.OnShutdown(NetworkRunner runner, ShutdownReason shutdownReason) { }
    void INetworkRunnerCallbacks.OnConnectedToServer(NetworkRunner runner) { }
    void INetworkRunnerCallbacks.OnConnectRequest(NetworkRunner runner, NetworkRunnerCallbackArgs.ConnectRequest request, byte[] token) { }
    void INetworkRunnerCallbacks.OnConnectFailed(NetworkRunner runner, Fusion.Sockets.NetAddress remoteAddress, Fusion.Sockets.NetConnectFailedReason reason) { }
    void INetworkRunnerCallbacks.OnUserSimulationMessage(NetworkRunner runner, SimulationMessagePtr message) { }
    void INetworkRunnerCallbacks.OnSessionListUpdated(NetworkRunner runner, List<SessionInfo> sessionList) { }
    void INetworkRunnerCallbacks.OnCustomAuthenticationResponse(NetworkRunner runner, Dictionary<string, object> data) { }
    void INetworkRunnerCallbacks.OnSceneLoadDone(NetworkRunner runner) { }
    void INetworkRunnerCallbacks.OnSceneLoadStart(NetworkRunner runner) { }
    void INetworkRunnerCallbacks.OnHostMigration(NetworkRunner runner, HostMigrationToken hostMigrationToken) { }

    public void OnObjectExitAOI(NetworkRunner runner, NetworkObject obj, PlayerRef player) { }

    public void OnObjectEnterAOI(NetworkRunner runner, NetworkObject obj, PlayerRef player) { }

    public void OnDisconnectedFromServer(NetworkRunner runner, NetDisconnectReason reason) { }

    public void OnReliableDataReceived(NetworkRunner runner, PlayerRef player, ReliableKey key, ArraySegment<byte> data) { }
    public void OnReliableDataProgress(NetworkRunner runner, PlayerRef player, ReliableKey key, float progress) { }
    #endregion
}
