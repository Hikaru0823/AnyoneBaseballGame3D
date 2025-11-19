using Fusion;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using System.Threading.Tasks;
using TMPro;
using Fusion.Sockets;
using System;
using UnityEngine.Events;
using UnityEngine.InputSystem;
using System.Reflection;
using System.IO;
using System.Linq;
using ExitGames.Client.Photon.StructWrapping;
using UnityEngine.SceneManagement;
using System.Collections.ObjectModel;
using KanKikuchi.AudioManager;

public class FusionLobbyManager : SimulationBehaviour, INetworkRunnerCallbacks
{
    [SerializeField] private DataScriptable _data;
    [SerializeField] private Canvas _loadingCanvas;
    [SerializeField] private Canvas _fusionLobbyCanvas;
    [SerializeField] private Panel _backGroundPanel;
    [SerializeField] private Panel _lobbyPanel;
    [SerializeField] private Panel _teamSelectPanel;
    [SerializeField] private Panel _roomPanel;

    [SerializeField] private NetworkRunner _networkRunner;
    [SerializeField] private TextMeshProUGUI[] _connectNumText; //各セッションの接続数表記用
    [SerializeField] private TextMeshProUGUI _totalConnectNum; //全セッション接続数の表記用
    [SerializeField] private TextMeshProUGUI[] _teamConnectNum; //0:White, 1:Red, 2:Observer の接続数表記用
    [SerializeField] private Button[] _teamConnectButton; //セッションに入るためのボタン
    [SerializeField] private Button[] _connectButtons; //チーム選択画面に入るためのボタン
    [SerializeField] private ReadyImage[] _whitePlayerName; //セッション内での名前表記用
    [SerializeField] private ReadyImage[] _redPlayerName;
    [SerializeField] private TextMeshProUGUI _observerConnectNum; //セッション内における観戦者の数
    [SerializeField] private TextMeshProUGUI[] _roomTitleText; //セッションのタイトル名
    [SerializeField] private Button[] _hideButton; //準備完了とピッチャー変更ボタン
    [SerializeField] private GameObject[] _teamHidePanel; 
    [SerializeField] private Button[] _teamEnterButton;
    [SerializeField] private Texture _commonTexture; //初期アイコン

    public UnityEvent onGameStart = new UnityEvent(); //全員準備完了したら呼び出す関数
    private bool _isJoingLobby = false;
    private bool _isJoingRoom = false;
    private bool _isSelectTeam = false;
    private Sprite _initSprite;
    private List<SessionInfo> _activeSessionInfoList = new(); //アクティブなセッションのリスト。ロビーからプロパティを参照するときに必要
    private string[] _activeSessionNames = new string[] { }; //セッション名からSessionInfoを検索するために必要
    public Texture[] playerImages = new Texture[20]; //各プレイヤーの画像情報 

    // Start is called before the first frame update
    async void Start()
    {
        foreach (var obj in _teamHidePanel)
            obj.SetActive(false);

        _loadingCanvas.enabled = true;
        _isJoingLobby = true;
        await JoinLobby(_networkRunner); //ロビーへ入る
        _loadingCanvas.enabled = false;
    }

    private async Task JoinLobby(NetworkRunner runner)
    {
        var result = await runner.JoinSessionLobby(SessionLobby.Custom, "MyCustomLobby");

        if (result.Ok)
        {
            _isJoingLobby = false;
            _lobbyPanel.SetVisible(true); //ルーム選択画面の表示
        }
        else
        {
            Debug.LogError($"Failed to Start: {result.ShutdownReason}");
        }
    }

    //セッション内の人数が変更されるたびに呼ばれる
    void INetworkRunnerCallbacks.OnSessionListUpdated(NetworkRunner runner, List<SessionInfo> sessionList)
    {
        Debug.Log($"Session List Updated with {sessionList.Count} session(s)");
        int totalPlayer = 0;
        int normalTotalPlayer = 0;
        int barrierFreeTotalPlayer = 0;
        foreach (TextMeshProUGUI text in _connectNumText)
            text.text = "0/10";
        _totalConnectNum.text = totalPlayer.ToString() + "/20";
        _activeSessionInfoList = new();
        _activeSessionNames = new string[] { };

        if (sessionList.Count > 0)
        {
            _activeSessionInfoList = sessionList;
            _activeSessionNames = new string[sessionList.Count];
            //人が入っているセッションの数だけ回す
            for (int i = 0; i < sessionList.Count; i++)
            {
                totalPlayer += sessionList[i].PlayerCount;　//全接続数の加算
                if(int.Parse(sessionList[i].Name[0].ToString()) < 4) //モード別全接続数の加算
                    normalTotalPlayer += sessionList[i].PlayerCount;
                else
                    barrierFreeTotalPlayer += sessionList[i].PlayerCount;

                _connectNumText[int.Parse((sessionList[i].Name[0]).ToString())-1].text = sessionList[i].PlayerCount.ToString() + "/" + sessionList[i].MaxPlayers; //接続数の表記

                //セッションの最大人数に達していたらボタンを押せないようにする
                if (sessionList[i].PlayerCount == sessionList[i].MaxPlayers || !sessionList[i].IsOpen)
                {
                    _connectButtons[int.Parse(sessionList[i].Name[0].ToString()) - 1].interactable = false;
                }
                else
                {
                    _connectButtons[int.Parse(sessionList[i].Name[0].ToString()) - 1].interactable = true;
                }

                _activeSessionNames[i] = sessionList[i].Name; 
            }

            //Photonの上限人数に達していたら全てのボタンを押せないようにする
            _totalConnectNum.text = totalPlayer.ToString() + "/20";

            if(totalPlayer > 19)
            {
                for (int i = 0; i < _connectButtons.Length; i++)
                {
                    _connectButtons[int.Parse(sessionList[i].Name) - 1].interactable = false;
                }
            }
        }
        SetTeamCount(_data.roomName);
    }


    async Task StartQuickMatch(NetworkRunner runner, int playerCount, string roomName)
    {
        var customProps = new Dictionary<string, SessionProperty>() {
            { Enum.GetName(typeof(PlayerRegister.TeamName), PlayerRegister.TeamName.White), (int)0 }, 
            { Enum.GetName(typeof(PlayerRegister.TeamName), PlayerRegister.TeamName.Red), (int)0 }, 
            { Enum.GetName(typeof(PlayerRegister.TeamName), PlayerRegister.TeamName.Observer), (int)0 },
            { "IsStart", false },
            { "State", "" }
        };

        var result = await runner.StartGame(new StartGameArgs()
        {
            GameMode = GameMode.Shared,
            PlayerCount = playerCount, //最大人数
            SessionName = roomName,
            SessionProperties = customProps
        });

        if (result.Ok)
        {
            if (GateUI(_teamSelectPanel))
            {
                _isJoingRoom =false;
                _roomPanel.SetVisible(true);
            }
        }
        else
        {
            Debug.LogError($"{result.ShutdownReason}");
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

    /// <summary>
    /// セッション内の名前や準備完了画像の変更
    /// </summary>
    public void SetPlayerStatus(PlayerObject plObj)
    {
        UpdateTeamPlayerCountProps();
        switch (plObj.TeamName)
        {
            case PlayerRegister.TeamName.White:
                _whitePlayerName[plObj.TeamIndex].ChangePlayerName(plObj.PlayerName);
                _whitePlayerName[plObj.TeamIndex].ChangePlayerImage(playerImages[plObj.Index]);
                break;
            case PlayerRegister.TeamName.Red:
                _redPlayerName[plObj.TeamIndex].ChangePlayerName(plObj.PlayerName);
                _redPlayerName[plObj.TeamIndex].ChangePlayerImage(playerImages[plObj.Index]);
                break;
            case PlayerRegister.TeamName.Observer:
                _observerConnectNum.text = PlayerRegister.Instance.GetTeamPlayers(PlayerRegister.TeamName.Observer).Length.ToString();
                return;
        }
        _observerConnectNum.text = PlayerRegister.Instance.GetTeamPlayers(PlayerRegister.TeamName.Observer).Length.ToString();
        if (plObj.isFirstPitcher && _data.netMode == DataScriptable.NetMode.Normal)
            SetPitcherImage(plObj.TeamIndex, plObj.TeamName);
        SetReadyImage(plObj.TeamIndex, plObj.TeamName, plObj.isReady);
    }

    /// <summary>
    /// セッション内の名前を削除
    /// </summary>
    public void RemovePlayerStatus(byte index, PlayerRegister.TeamName team)
    {
        switch (team)
        {
            case PlayerRegister.TeamName.White:
                _whitePlayerName[index].Init();
                break;
            case PlayerRegister.TeamName.Red:
                _redPlayerName[index].Init();
                break;
            case PlayerRegister.TeamName.Observer:
                return;
        }
    }

    /// <summary>
    /// 準備完了時の状態にさせる
    /// </summary>
    public void SetReadyImage(byte index, PlayerRegister.TeamName team, bool isReady)
    {
        if (team == PlayerRegister.TeamName.White)
            _whitePlayerName[index].ChangeReady(isReady);
        else if(team == PlayerRegister.TeamName.Red)
            _redPlayerName[index].ChangeReady(isReady);
    }

    /// <summary>
    /// 準備完了時の状態にさせる
    /// </summary>
    public void SetPitcherImage(byte index, PlayerRegister.TeamName team)
    {
        foreach(var player in PlayerRegister.Instance.GetTeamPlayers(team))
        {
            if(PlayerRegister.GetPlayer(player).isFirstPitcher && PlayerRegister.GetPlayer(player).TeamIndex != index)
            { 
                PlayerRegister.GetPlayer(player).isFirstPitcher = false;
                PlayerRegister.GetPlayer(player).PlayerMode = PlayerRegister.PlayerMode.Waiting;
            }
        }
        if (team == PlayerRegister.TeamName.White)
            _whitePlayerName[index].ChangePitcher();
        else
            _redPlayerName[index].ChangePitcher();
    }

    public void GameStart()
    {
        _backGroundPanel.SetVisible(false);
        _roomPanel.SetVisible(false);
        UpdateIsStartProps();
        onGameStart.Invoke();
    }

    private bool SetTeamCount(string roomName, PlayerRegister.TeamName team = PlayerRegister.TeamName.Observer)
    {
        if(!_activeSessionNames.Contains(roomName))
        {
            foreach (var text in _teamConnectNum)
                text.text = "0";
            foreach (var button in _teamConnectButton)
                button.interactable = true;
            return true;
        }

        var enteredSession = _activeSessionInfoList[Array.IndexOf(_activeSessionNames, roomName)];
        for (int i = 0; i < _teamConnectNum.Length; i++)
        {
            //入ったセッションのプロパティを読み、各チームの接続数を表記する
            var num = (int)enteredSession.Properties[((PlayerRegister.TeamName)i).ToString()];
            _teamConnectNum[i].text = num.ToString();
            _teamConnectButton[i].interactable = true;
            if (((num > 4 || (bool)enteredSession.Properties["IsStart"]) && i != 2) || (num > 9 && i == 2))
            { 
                _teamConnectButton[i].interactable = false;
            }
        }

        return _teamConnectButton[(int)team].interactable;
    }

    public void UpdateTeamPlayerCountProps()
    {
        var customProps = PlayerRegister.Instance.GetProperties(Runner.SessionInfo.Properties);
        foreach (PlayerRegister.TeamName value in Enum.GetValues(typeof(PlayerRegister.TeamName)))
            customProps[Enum.GetName(typeof(PlayerRegister.TeamName), value)] = (int)PlayerRegister.Instance.GetTeamPlayers(value).Length;
        Runner.SessionInfo.UpdateCustomProperties(customProps);
    }

    public void UpdateIsStartProps()
    {
        var customProps = PlayerRegister.Instance.GetProperties(Runner.SessionInfo.Properties);
        customProps["IsStart"] = true;
        Runner.SessionInfo.UpdateCustomProperties(customProps);
    }

    #region OnButtonClicked
    public void OnRoomButtonClicked(Button button)
    {
        if (int.Parse(button.name[0].ToString()) > 3)
        {    
            _data.netMode = DataScriptable.NetMode.BarrierFree;
            _hideButton[0].gameObject.SetActive(false);
        }
        else
        {   
            _data.netMode = DataScriptable.NetMode.Normal;
            _hideButton[0].gameObject.SetActive(true);
        }

        _data.roomName = button.name;
        SetTeamCount(_data.roomName);
        foreach (var text in _roomTitleText)
            text.text = "ルーム" + _data.roomName[0];

        if (GateUI(_lobbyPanel))
        {
            _teamSelectPanel.SetVisible(true);
        }
    }

    public async void OnTeamButtonClicked(Button button)
    {
        if (!SetTeamCount(_data.roomName, (PlayerRegister.TeamName)Enum.Parse(typeof(PlayerRegister.TeamName), button.name)))
            return;

        _data.initTeamName = (PlayerRegister.TeamName)Enum.Parse(typeof(PlayerRegister.TeamName), button.name);
        if(_data.initTeamName == PlayerRegister.TeamName.Observer)
            foreach (var hideButton in _hideButton)
                hideButton.interactable = false;

        _loadingCanvas.enabled = true;
        _isJoingRoom = true;
        await StartQuickMatch(_networkRunner, 10, _data.roomName); //ルームに入る
        _loadingCanvas.enabled = false;
    }

    public void OnReloadButtonClicked()
    {
        SetTeamCount(_data.roomName);
    }

    public void OnReturnButtonClicked()
    {
        if(GateUI(_teamSelectPanel))
        { 
            _lobbyPanel.SetVisible(true);
            return;
        }

        if(GateUI(_roomPanel))
        {
            Runner.Shutdown();
            FadeManager.Instance.LoadScene("GameScene", 1.0f);
        }
    }

    public void OnPitcherButtonClicked()
    {
        if (PlayerRegister.GetPlayer(_networkRunner.LocalPlayer).PlayerMode == PlayerRegister.PlayerMode.Pitcher)
            return;

        PlayerRegister.GetPlayer(_networkRunner.LocalPlayer).isFirstPitcher = true;
        PlayerRegister.GetPlayer(_networkRunner.LocalPlayer).PlayerMode = PlayerRegister.PlayerMode.Pitcher;
        PlayerRegister.GetPlayer(Runner.LocalPlayer).RPC_SetPitcherImage();
    }

    public void OnReadyButtonClicked()
    {
        PlayerRegister.GetPlayer(_networkRunner.LocalPlayer).isReady = !PlayerRegister.GetPlayer(_networkRunner.LocalPlayer).isReady;
        PlayerRegister.GetPlayer(_networkRunner.LocalPlayer).RPC_IsReadyChanged();
    }

    public void OnTeamChangeButtonClicked()
    {
        _isSelectTeam = !_isSelectTeam;

        var plObj = PlayerRegister.GetPlayer(Runner.LocalPlayer);
        if (plObj.isReady)
        {
            plObj.isReady = false;
            plObj.RPC_IsReadyChanged();
        }

        foreach (var obj in _teamHidePanel)
            obj.SetActive(_isSelectTeam);

        foreach (var hideButton in _hideButton)
        {   
            if(plObj.TeamName != PlayerRegister.TeamName.Observer)
                hideButton.interactable = !_isSelectTeam; 
        }

        if (!_isSelectTeam)
            return;

        foreach (var button in _teamEnterButton)
        {
            PlayerRegister.TeamName team = (PlayerRegister.TeamName)Enum.Parse(typeof(PlayerRegister.TeamName), button.name);
            button.interactable = true;
            if (PlayerRegister.Instance.GetTeamPlayers(team).Length >= PlayerRegister.Instance.capacityByTeam[team])
                button.interactable = false;
        }
    }

    public void OnTeamEnterButtonClicked(Button button)
    {
        var plObj = PlayerRegister.GetPlayer(Runner.LocalPlayer);
        plObj.RPC_RemovePlayerStatus(plObj.TeamIndex, plObj.TeamName);
        PlayerRegister.Instance.Server_Remove(plObj.Ref, plObj.Index);
        PlayerRegister.Instance.Server_AddMyself(plObj.Ref, plObj, (PlayerRegister.TeamName)Enum.Parse(typeof(PlayerRegister.TeamName), button.name));
        OnTeamChangeButtonClicked();
    }

    #endregion

    public void SetCommonPlayerImage(byte index)
    {
        playerImages[index] = _commonTexture;
        var plObj = PlayerRegister.GetPlayerByIndex((byte)index);
        if (plObj.TeamName == PlayerRegister.TeamName.White)
        {
            _whitePlayerName[plObj.TeamIndex].ChangePlayerImage(_commonTexture);
        }
        else if (plObj.TeamName == PlayerRegister.TeamName.Red)
        {
            _redPlayerName[plObj.TeamIndex].ChangePlayerImage(_commonTexture);
        }
    }

    public void SetPlayerImage(byte index, byte[] data)
    {
        Texture2D texture = new Texture2D(1, 1);
        texture.LoadImage(data);
        playerImages[index] = texture;
        var plObj = PlayerRegister.GetPlayerByIndex((byte)index);
        if (plObj.TeamName == PlayerRegister.TeamName.White)
        {
            _whitePlayerName[plObj.TeamIndex].ChangePlayerImage(texture);
        }
        else if (plObj.TeamName == PlayerRegister.TeamName.Red)
        {
            _redPlayerName[plObj.TeamIndex].ChangePlayerImage(texture);
        }
    }

    #region INetworkRunnerCallbacks
    public void OnReliableDataReceived(NetworkRunner runner, PlayerRef player, ReliableKey key, ArraySegment<byte> data)
    {
        key.GetInts(out int index0, out int index1, out int index2, out int index3);
        if (index1 == 1)
        {
            SetCommonPlayerImage((byte)index0);
            return;
        }
        SetPlayerImage((byte)index0, data.ToArray());
    }

    public void OnReliableDataProgress(NetworkRunner runner, PlayerRef player, ReliableKey key, float progress)
    {
        key.GetInts(out int index0, out int index1, out int index2, out int index3);
        var plObj = PlayerRegister.GetPlayerByIndex((byte)index0);
        if(plObj.TeamName == PlayerRegister.TeamName.White)
        {
            _whitePlayerName[plObj.TeamIndex].gazeImage.fillAmount = progress;
        }
        else if(plObj.TeamName == PlayerRegister.TeamName.Red)
        {
            _redPlayerName[plObj.TeamIndex].gazeImage.fillAmount = progress;
        }
    }
    void INetworkRunnerCallbacks.OnPlayerJoined(NetworkRunner runner, PlayerRef player) { }
    void INetworkRunnerCallbacks.OnPlayerLeft(NetworkRunner runner, PlayerRef player) { }
    void INetworkRunnerCallbacks.OnInput(NetworkRunner runner, NetworkInput input) {}
    void INetworkRunnerCallbacks.OnInputMissing(NetworkRunner runner, PlayerRef player, NetworkInput input) { }
    void INetworkRunnerCallbacks.OnShutdown(NetworkRunner runner, ShutdownReason shutdownReason) 
    {
        Debug.Log(shutdownReason);
        if(_isJoingLobby || _isJoingRoom)
        {   
            FindObjectOfType<UIManager>().errorPanel.SetVisible(true);
            FindObjectOfType<UIManager>().hideImage.enabled = true;
        }

    }
    void INetworkRunnerCallbacks.OnConnectedToServer(NetworkRunner runner) { }
    void INetworkRunnerCallbacks.OnConnectRequest(NetworkRunner runner, NetworkRunnerCallbackArgs.ConnectRequest request, byte[] token) { }
    void INetworkRunnerCallbacks.OnConnectFailed(NetworkRunner runner, Fusion.Sockets.NetAddress remoteAddress, Fusion.Sockets.NetConnectFailedReason reason) { }
    void INetworkRunnerCallbacks.OnUserSimulationMessage(NetworkRunner runner, SimulationMessagePtr message) { }
    void INetworkRunnerCallbacks.OnCustomAuthenticationResponse(NetworkRunner runner, Dictionary<string, object> data) { }
    void INetworkRunnerCallbacks.OnSceneLoadStart(NetworkRunner runner) { }
    void INetworkRunnerCallbacks.OnSceneLoadDone(NetworkRunner runner) { }
    void INetworkRunnerCallbacks.OnHostMigration(NetworkRunner runner, HostMigrationToken hostMigrationToken) { }

    public void OnObjectExitAOI(NetworkRunner runner, NetworkObject obj, PlayerRef player) { }

    public void OnObjectEnterAOI(NetworkRunner runner, NetworkObject obj, PlayerRef player) { }

    public void OnDisconnectedFromServer(NetworkRunner runner, NetDisconnectReason reason) { }
    #endregion
}
