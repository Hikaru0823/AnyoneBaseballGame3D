using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "DataFile", menuName = "Data", order = 0)]
public class DataScriptable : UnityEngine.ScriptableObject, ISerializationCallbackReceiver
{
    public enum Mode 
    {
        Normal, Universal, BarrierFree, Evaluation, TwoPlayer, Network
    }

    public enum NetMode
    {
        Normal, BarrierFree
    }

    [SerializeField] public bool initisEyeMoTActive = true;
    [SerializeField] public bool initisUniVersion = false;
    [SerializeField] public Mode mode = Mode.Normal;
    [SerializeField] public NetMode netMode = NetMode.Normal;

    //�ꎞ�I
    [NonSerialized] public bool isEyeMoTActive;
    [NonSerialized] public bool isEndless = false;
    [NonSerialized] public bool isLoggerEnable = false;
    [NonSerialized] public bool isUniVersion;
    [NonSerialized] public bool isSelectInputField = false;
    [NonSerialized] public string roomName;
    [NonSerialized] public PlayerRegister.TeamName initTeamName;
    [NonSerialized] public byte[] playerImageData;

    //�ۑ�
    [NonSerialized] public bool isButterPos = true; //  true:�E  false:��
    [NonSerialized] public string MyPlayerName;
    [NonSerialized] public string[] KeyCodes = new string[] {"F", "G", "H", "D","SPACE"};
    [NonSerialized] public int isDefaultKey;
    [NonSerialized] public float pichWaitTime = 5f;
    [NonSerialized] public bool isDefence = true;
    [NonSerialized] public string swingButtonPosR;
    [NonSerialized] public string swingButtonPosL;
    [NonSerialized] public int imageIndex = 0;
    [NonSerialized] public string id;
    [NonSerialized] public float angularVelocity = 2.5f;



    public void OnAfterDeserialize()
    {
        // Editor��ł͍Đ����ɕύX����ScriptableObject���̒l�����s�I�����ɏ����Ȃ��B
        // ���̂��߁A�����l�Ǝ��s���Ɏg���ϐ��͕����Ă����A����������K�v������B
        isEyeMoTActive = initisEyeMoTActive;
        isUniVersion = initisUniVersion;
        isLoggerEnable = false;
    }

    public void OnBeforeSerialize() { /* do nothing */ }
}
