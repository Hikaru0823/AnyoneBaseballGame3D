using System;
using UnityEngine;
using System.Collections.Generic;
using Fusion;
using UnityEngine.UI;
using System.Net;

/// <summary>
/// Companion component for <see cref="MyNetworkStarter"/>. Automatically added as needed for rendering in-game networking IMGUI.
/// </summary>
[RequireComponent(typeof(MyNetworkStarter))]
[ScriptHelp(BackColor = ScriptHeaderBackColor.Steel)]
public class Mutching : Fusion.Behaviour
{
    /// <summary>
    /// When enabled, the in-game user interface buttons can be activated with the keys H (Host), S (Server) and C (Client).
    /// </summary>
    [InlineHelp]
    public bool EnableHotkeys;

    MyNetworkStarter _networkDebugStart;
    string _clientCount;
    bool _isMultiplePeerMode;

    Dictionary<MyNetworkStarter.Stage, string> _nicifiedStageNames;

#if UNITY_EDITOR

    protected virtual void Reset()
    {
        _networkDebugStart = EnsureNetworkDebugStartExists();
        _clientCount = _networkDebugStart.AutoClients.ToString();
    }

#endif

    protected virtual void OnValidate()
    {
        ValidateClientCount();
    }

    protected void ValidateClientCount()
    {
        if (_clientCount == null)
        {
            _clientCount = "1";
        }
        else
        {
            _clientCount = System.Text.RegularExpressions.Regex.Replace(_clientCount, "[^0-9]", "");
        }
    }
    protected int GetClientCount()
    {
        try
        {
            return Convert.ToInt32(_clientCount);
        }
        catch
        {
            return 0;
        }
    }

    protected virtual void Awake()
    {

        _nicifiedStageNames = ConvertEnumToNicifiedNameLookup<MyNetworkStarter.Stage>("Fusion Status: ");
        _networkDebugStart = EnsureNetworkDebugStartExists();
        _clientCount = _networkDebugStart.AutoClients.ToString();
        ValidateClientCount();
    }
    protected virtual void Start()
    {
        _isMultiplePeerMode = NetworkProjectConfig.Global.PeerMode == NetworkProjectConfig.PeerModes.Multiple;
    }

    protected MyNetworkStarter EnsureNetworkDebugStartExists()
    {
        if (_networkDebugStart)
        {
            if (_networkDebugStart.gameObject == gameObject)
                return _networkDebugStart;
        }

        if (TryGetBehaviour<MyNetworkStarter>(out var found))
        {
            _networkDebugStart = found;
            return found;
        }

        _networkDebugStart = AddBehaviour<MyNetworkStarter>();
        return _networkDebugStart;
    }

    private void Update()
    {

        var nds = EnsureNetworkDebugStartExists();

        var currentstage = nds.CurrentStage;
        if (currentstage != MyNetworkStarter.Stage.Disconnected)
        {
            return;
        }

        if (EnableHotkeys)
        {
            if (Input.GetKeyDown(KeyCode.P))
            {
                if (_isMultiplePeerMode)
                {
                    StartMultipleSharedClients(nds);
                }
                else
                {
                    nds.StartSharedClient();
                }
            }
        }
    }

    public void OnButtonClicked(Button button)
    {
        var nds = EnsureNetworkDebugStartExists();
        switch (button.name)
        {
            case "Room0Button":
                if (_isMultiplePeerMode)
                {
                    nds.DefaultRoomName = "0";
                    StartMultipleSharedClients(nds);
                }
                else
                {
                    nds.DefaultRoomName = "0";
                    nds.StartSharedClient();
                }
                break;
            case "Room1Button":
                if (_isMultiplePeerMode)
                {
                    nds.DefaultRoomName = "1";
                    StartMultipleSharedClients(nds);
                }
                else
                {
                    nds.DefaultRoomName = "1";
                    nds.StartSharedClient();
                }
                break;
            case "Room2Button":
                if (_isMultiplePeerMode)
                {
                    nds.DefaultRoomName = "2";
                    StartMultipleSharedClients(nds);
                }
                else
                {
                    nds.DefaultRoomName = "2";
                    nds.StartSharedClient();
                }
                break;
        }
    }

    private void StartMultipleSharedClients(MyNetworkStarter nds)
    {
        int count;
        try
        {
            count = Convert.ToInt32(_clientCount);
        }
        catch
        {
            count = 0;
        }
        nds.StartMultipleSharedClients(count);
    }

    // TODO Move to a utility
    public static Dictionary<T, string> ConvertEnumToNicifiedNameLookup<T>(string prefix = null, Dictionary<T, string> nonalloc = null) where T : System.Enum
    {

        System.Text.StringBuilder sb = new System.Text.StringBuilder();

        if (nonalloc == null)
        {
            nonalloc = new Dictionary<T, string>();
        }
        else
        {
            nonalloc.Clear();
        }

        var names = Enum.GetNames(typeof(T));
        var values = Enum.GetValues(typeof(T));
        for (int i = 0, cnt = names.Length; i < cnt; ++i)
        {
            sb.Clear();
            if (prefix != null)
            {
                sb.Append(prefix);
            }
            var name = names[i];
            for (int n = 0; n < name.Length; n++)
            {
                // If this character is a capital and it is not the first character add a space.
                // This is because we don't want a space before the word has even begun.
                if (char.IsUpper(name[n]) == true && n != 0)
                {
                    sb.Append(" ");
                }

                // Add the character to our new string
                sb.Append(name[n]);
            }
            nonalloc.Add((T)values.GetValue(i), sb.ToString());
        }
        return nonalloc;
    }
#if UNITY_EDITOR

    public static T GetAsset<T>(string Guid) where T : UnityEngine.Object
    {
        var path = UnityEditor.AssetDatabase.GUIDToAssetPath(Guid);
        if (string.IsNullOrEmpty(path))
        {
            return null;
        }
        else
        {
            return UnityEditor.AssetDatabase.LoadAssetAtPath<T>(path);
        }
    }
#endif
}
