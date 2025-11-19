using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using System.IO;

public class SaveDirector : MonoBehaviour
{
    [SerializeField] private DataScriptable data = default;

    private string beforeScene;
    private CSVManager csvManager;
    string settingDirPath = Application.dataPath + "/../YOUR_RESOURCES/Setting";
    string settingFilePath = "data.csv";

    private string[] saveStrings =
    {
        "MyPlayerName", "KeyCode1", "KeyCode2", "KeyCode3", "KeyCode4", "KeyCode5", "IsDefault", "PichWaitTime",
        "SwingButtonPositionR", "SwingButtonPositionL", "ImageIndex", "UUID", "AngularVelocity"
    };
    string[] modifiedData;

    void Awake()
    {
        beforeScene = SceneManager.GetActiveScene().name;
        SceneManager.activeSceneChanged += OnActiveSceneChanged;
        csvManager = new();

        //YOUR_RESOUSES�t�H���_�[�ɐڑ�
        string Path = Application.dataPath + "/../YOUR_RESOURCES";

        if (!Directory.Exists(Path))
            Directory.CreateDirectory(Path);

        #if UNITY_WEBGL
        SetPlayerPref();
        #else
        SetCSVData();
        #endif
    }

    void OnActiveSceneChanged(Scene prevScene, Scene nextScene)
    {
        if (beforeScene == "GameScene" && nextScene.name == "TitleScene")
            Save();
        if (beforeScene == "TitleScene" && nextScene.name == "GameScene")
            Save();
        //�J�ڌ�̃V�[�������u�P�O�̃V�[�����v�Ƃ��ĕێ�
        beforeScene = nextScene.name;
    }

    public void OnApplicationQuit()
    {
        Save();
    }

    public void ResetData()
    {
        data.MyPlayerName = "";
        data.KeyCodes[0] = "F";
        data.KeyCodes[1] = "G";
        data.KeyCodes[2] = "H";
        data.KeyCodes[3] = "D";
        data.KeyCodes[4] = "";
        data.isDefaultKey = 1;
        data.pichWaitTime = 5;
        data.swingButtonPosR = "(420, -173, 0)";
        data.swingButtonPosL = "(-420, -173, 0)";
        data.imageIndex = 0;
        data.id = "";
        data.angularVelocity = 2.5f;
    }

    private void SetPlayerPref()
    {
        data.MyPlayerName = PlayerPrefs.GetString("prefMyPlayerName", "");
        data.KeyCodes[0] = PlayerPrefs.GetString("prefKeyCode1", "F");
        data.KeyCodes[1] = PlayerPrefs.GetString("prefKeyCode2", "G");
        data.KeyCodes[2] = PlayerPrefs.GetString("prefKeyCode3", "H");
        data.KeyCodes[3] = PlayerPrefs.GetString("prefKeyCode4", "D");
        data.KeyCodes[4] = PlayerPrefs.GetString("prefKeyCode5", "");
        data.isDefaultKey = PlayerPrefs.GetInt("prefIsDefaultKey", 1);
        data.pichWaitTime = PlayerPrefs.GetFloat("prefPichWaitTime", 5);
        data.swingButtonPosR = PlayerPrefs.GetString("prefSwingButtonPosR", "(420, -173, 0)");
        data.swingButtonPosL = PlayerPrefs.GetString("prefSwingButtonPosL", "(-420, -173, 0)");
        data.imageIndex = PlayerPrefs.GetInt("prefImageIndex", 0);
        data.id = PlayerPrefs.GetString("prefID", "");
        data.angularVelocity = PlayerPrefs.GetFloat("prefAngularVelocity", 2.5f);
    }

    private void SetCSVData()
    {
        List<string[]> csvData = new List<string[]>();
        //CSV�t�@�C����ǂݍ���
        csvData = csvManager.CSVRead(settingDirPath, settingFilePath);

        if(csvData.Count != saveStrings.Length)
        {
            ResetData();
        }
        else
        {
            data.MyPlayerName = csvData[0][1];
            data.KeyCodes[0] = csvData[1][1];
            data.KeyCodes[1] = csvData[2][1];
            data.KeyCodes[2] = csvData[3][1];
            data.KeyCodes[3] = csvData[4][1];
            data.KeyCodes[4] = csvData[5][1];
            data.isDefaultKey = int.Parse(csvData[6][1]);
            data.pichWaitTime = float.Parse(csvData[7][1]);
            data.swingButtonPosR = string.Join(",", csvData[8][1..4]);
            data.swingButtonPosL = string.Join(",", csvData[9][1..4]);
            data.imageIndex = int.Parse(csvData[10][1]);
            data.id = csvData[11][1];
            data.angularVelocity = float.Parse(csvData[12][1]);
        }
    }

    public void Save()
    {
        #if UNITY_WEBGL
        SaveToPlayerPref();
        #else
        SaveToCSV();
        #endif
    }

    private void SaveToPlayerPref()
    {
        PlayerPrefs.SetString("prefMyPlayerName", data.MyPlayerName);
        PlayerPrefs.SetString("prefKeyCode1", data.KeyCodes[0]);
        PlayerPrefs.SetString("prefKeyCode2", data.KeyCodes[1]);
        PlayerPrefs.SetString("prefKeyCode3", data.KeyCodes[2]);
        PlayerPrefs.SetString("prefKeyCode4", data.KeyCodes[3]);
        PlayerPrefs.SetString("prefKeyCode5", data.KeyCodes[4]);
        PlayerPrefs.SetInt("prefIsDefaultKey", data.isDefaultKey);
        PlayerPrefs.SetFloat("prefPichWaitTime", data.pichWaitTime);
        PlayerPrefs.SetString("prefSwingButtonPosR", data.swingButtonPosR);
        PlayerPrefs.SetString("prefSwingButtonPosL", data.swingButtonPosL);
        PlayerPrefs.SetInt("prefImageIndex", data.imageIndex);
        PlayerPrefs.SetString("prefID", data.id);
        PlayerPrefs.SetFloat("prefAngularVelocity", data.angularVelocity);
        PlayerPrefs.Save();
        Debug.Log("PlayerPref:Save Complete");
    }

    private void SaveToCSV()
    {
        List<string[]> modifiedCSVData = new List<string[]>();
        modifiedData = new string[]
        {
            data.MyPlayerName, data.KeyCodes[0], data.KeyCodes[1], data.KeyCodes[2], data.KeyCodes[3], data.KeyCodes[4],
            data.isDefaultKey.ToString(), data.pichWaitTime.ToString(), data.swingButtonPosR, data.swingButtonPosL,
            data.imageIndex.ToString(), data.id, data.angularVelocity.ToString()
        };

        for (int i = 0; i < modifiedData.Length; i++) 
        {
            modifiedCSVData.Add(new string[] { saveStrings[i], modifiedData[i] });
        }
        csvManager.CSVWrite(modifiedCSVData, settingDirPath + "/" +  settingFilePath);
        Debug.Log("CSV:Save Complete");
    }
}
