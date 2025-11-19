using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Networking;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using System.IO;
using System;
using KanKikuchi.AudioManager;

public class SoundsDirector : MonoBehaviour
{
    #region Singleton

    private static SoundsDirector instance;

    public static SoundsDirector Instance
    {
        get
        {
            if (instance == null)
            {
                instance = (SoundsDirector)FindObjectOfType(typeof(SoundsDirector));

                if (instance == null)
                {
                    Debug.LogError(typeof(SoundsDirector) + "is nothing");
                }
            }

            return instance;
        }
    }

    #endregion Singleton

    [SerializeField] public AudioSource bGMAudioSource;
    [SerializeField] public AudioSource sEAudioSource;
    [SerializeField] public AudioSource lowSEAudioSource;
    [SerializeField] private AudioClip[] bGMAudioClips;
    [SerializeField] public AudioClip[] sEAudioClips;
    [SerializeField] private List<Sprite> bGMImage;
    [SerializeField] private GameObject bGMButton;
    [SerializeField] private DataScriptable data;
    [SerializeField] private AudioClip[] voiceAudioClips;
    [SerializeField] private AudioClip[] ogisuVoiceAudioClips;

    private string beforeScene;
    private bool isSEOn = true;
    private bool isBGMOn = true;
    private bool isClip = true;
    private AudioClip[] customSEClips;
    private string[] filesName;

    public void Awake()
    {
        if (this != Instance)
        {
            Destroy(this.gameObject);
            return;
        }

        DontDestroyOnLoad(this.gameObject);
    }

    void Start()
    {
        bGMButton.GetComponent<Image>().sprite = bGMImage[0];
        beforeScene = SceneManager.GetActiveScene().name;//�N�����̃V�[���� �������Ă���
        BGMManager.Instance.Play(BGMPath.COMPETE, volumeRate: 0.5f, isLoop: true);

#if UNITY_WEBGL
        //SetAudioClipsWithWEBGL();
#else
        //SetAudioClips();
#endif

        //�V�[�����؂�ւ�������ɌĂ΂�郁�\�b�h��o�^
        SceneManager.activeSceneChanged += OnActiveSceneChanged;
    }

    private void Update()
    {
        var keyboard = Keyboard.current;
        if (keyboard != null)
        {
            if (keyboard.bKey.wasReleasedThisFrame)
            {
                ChangeSoundState();
            }
        }
    }

    public void OnButtonClicked(Button button)
    {
        this.sEAudioSource.PlayOneShot(this.sEAudioClips[1]);
        switch (button.name)
        {
            case "SoundsButton":
                ChangeSoundState();
                break;
        }
    }

    private void ChangeSoundState()
    {
        if (isBGMOn == true && isSEOn == true)
        {
            bGMButton.GetComponent<Image>().sprite = bGMImage[1];
            BGMManager.Instance.ChangeBaseVolume(0);
            isBGMOn = false;
        }
        else if (isBGMOn == false && isSEOn == true)
        {
            bGMButton.GetComponent<Image>().sprite = bGMImage[2];
            SEManager.Instance.ChangeBaseVolume(0);
            BGMManager.Instance.ChangeBaseVolume(0.5f);
            isBGMOn = true;
            isSEOn = false;
        }
        else if (isBGMOn == true && isSEOn == false)
        {
            bGMButton.GetComponent<Image>().sprite = bGMImage[3];
            BGMManager.Instance.ChangeBaseVolume(0);
            isBGMOn = false;
        }
        else
        {
            bGMButton.GetComponent<Image>().sprite = bGMImage[0];
            SEManager.Instance.ChangeBaseVolume(1);
            BGMManager.Instance.ChangeBaseVolume(0.5f);
            isBGMOn = true;
            isSEOn = true;
        }
    }

    //�V�[�����؂�ւ�������ɌĂ΂�郁�\�b�h�@
    void OnActiveSceneChanged(Scene prevScene, Scene nextScene)
    {
        //�V�[�����ǂ��ς�������Ŕ���
        //Scene1����Scene2��
        if (beforeScene == "TitleScene" && nextScene.name == "GameScene")
        {
            BGMManager.Instance.Play(BGMPath.MAJOUR, volumeRate: 0.5f, isLoop: true);
        }

        if (beforeScene == "GameScene" && nextScene.name == "TitleScene")
        {
            BGMManager.Instance.Play(BGMPath.COMPETE, volumeRate: 0.5f, isLoop: true);
        }

        //�J�ڌ�̃V�[�������u�P�O�̃V�[�����v�Ƃ��ĕێ�
        beforeScene = nextScene.name;
    }

    //public void OnPlaySE(Vector3 pos, int num)
    //{
    //    if (isSEOn)
    //    {
    //        transform.position = pos;
    //        sEAudioSource.PlayOneShot(sEAudioClips[num]);
    //    }
    //}

    private void SetAudioClips()
    {
        //YOUR_RESOUSES�t�H���_�[�ɐڑ�
        string audioPath = Application.dataPath + "/../YOUR_RESOURCES/Uchida";

        if (!Directory.Exists(audioPath))
            Directory.CreateDirectory(audioPath);

        //�t�H���_�[���̃t�@�C����S�擾
        string[] files = Directory.GetFiles(audioPath, "*", SearchOption.AllDirectories);
        if (files.Length == 0)
        {
            //isClip = false;
            filesName = new string[ogisuVoiceAudioClips.Length];
            customSEClips = new AudioClip[ogisuVoiceAudioClips.Length];
            for (int i = 0; i < ogisuVoiceAudioClips.Length; i++)
            {
                filesName[i] = ogisuVoiceAudioClips[i].name;
                customSEClips[i] = ogisuVoiceAudioClips[i];
            }
            return;
        }
        filesName = new string[files.Length];
        customSEClips = new AudioClip[files.Length];

        for (int i = 0; i < files.Length; i++)
        {
            filesName[i] = Path.GetFileNameWithoutExtension(files[i]);
            StartCoroutine(GetAudioClip(files[i], i));
        }
    }

    private void SetAudioClipsWithWEBGL()
    {
        if (data.isUniVersion)
        {
            filesName = new string[voiceAudioClips.Length];
            customSEClips = new AudioClip[voiceAudioClips.Length];
            for (int i = 0; i < voiceAudioClips.Length; i++)
            {
                filesName[i] = voiceAudioClips[i].name;
                customSEClips[i] = voiceAudioClips[i];
            }
        }
        else
        {
            filesName = new string[ogisuVoiceAudioClips.Length];
            customSEClips = new AudioClip[ogisuVoiceAudioClips.Length];
            for (int i = 0; i < ogisuVoiceAudioClips.Length; i++)
            {
                filesName[i] = ogisuVoiceAudioClips[i].name;
                customSEClips[i] = ogisuVoiceAudioClips[i];
            }
        }
    }

    IEnumerator GetAudioClip(string fileName, int num)
    {
        using (UnityWebRequest www = UnityWebRequestMultimedia.GetAudioClip("file:///" + fileName, GetAudioType(fileName)))
        {
            yield return www.SendWebRequest();

            if (www.result == UnityWebRequest.Result.ConnectionError)
            {
                Debug.Log(www.error);
            }
            else
            {
                customSEClips[num] = DownloadHandlerAudioClip.GetContent(www);
            }
        }
    }
    private AudioType GetAudioType(string uri)
    {
        switch (Path.GetExtension(uri).ToLower())
        {
            case ".ogg":
                return AudioType.OGGVORBIS;
            case ".mp3":
                return AudioType.MPEG;
            case ".mp4":
                return AudioType.MPEG;
            case ".wav":
                return AudioType.WAV;
            default:
                return AudioType.UNKNOWN;
        }
    }

    //public void OnPlayCustomSE(string audioName)
    //{
    //        if (isSEOn && isClip && Array.Exists(filesName, x => x == audioName))
    //        {
    //            transform.position = pos;
    //            sEAudioSource.PlayOneShot(customSEClips[Array.IndexOf(filesName, audioName)]);
    //        }
    //}

    //public void OnChangeBGM(Vector3 pos, int num)
    //{
    //    bGMAudioSource.clip = bGMAudioClips[num];
    //    if (isBGMOn)
    //        bGMAudioSource.Play();
    //}

    //public IEnumerator PlayLowSE(float time)
    //{
    //    lowSEAudioSource.Play();
    //    yield return new WaitForSeconds(time);
    //    lowSEAudioSource.Stop();
    //}
}
