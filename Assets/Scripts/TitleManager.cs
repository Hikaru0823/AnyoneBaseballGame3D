using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using Unity.VisualScripting.Antlr3.Runtime;
using UnityEngine.Networking;
using System.IO;
using System.Threading.Tasks;
using System;
using System.Runtime.InteropServices;
using KanKikuchi.AudioManager;

public class TitleManager : MonoBehaviour
{
    [SerializeField] private Canvas optionCanvas = default;
    [SerializeField] DataScriptable data;
    [SerializeField] private GameObject confirmURLPanel;

    OptionDirector optionDirector;
    SaveDirector saveDirector;
    int activeCanvasCount = 0;
    [DllImport("__Internal")]
    private static extern void OpenToBlankWindow(string _url);

    async void Start()
    {
        //�ŏ��Ɏ擾
        optionDirector = GameObject.FindObjectOfType<OptionDirector>();
        saveDirector = GameObject.FindObjectOfType<SaveDirector>();
        data.mode = DataScriptable.Mode.Normal;

        await Task.Delay(100);
        //soundsDirector.OnPlayCustomSE(transform.position, "daredemoHigh");
    }

    // Update is called once per frame
    void Update()
    {
        if (data.isSelectInputField)
            return;

        var keyboard = Keyboard.current;
        if (keyboard != null)
        {
            if (keyboard.escapeKey.wasReleasedThisFrame)
            {
                SEManager.Instance.Play(SEPath.CANCEL);
                GameObject[] escCanvas = GameObject.FindGameObjectsWithTag("ESCtoClose");
                foreach (GameObject canvas in escCanvas)
                {
                    if (canvas.GetComponent<Canvas>().enabled)
                    {
                        activeCanvasCount++;
                        canvas.GetComponent<Canvas>().enabled = false;
                    }
                }
                if (activeCanvasCount == 0 && data.isEyeMoTActive)
                {
#if UNITY_EDITOR
                    UnityEditor.EditorApplication.isPlaying = false;
#else
                    Application.Quit();
#endif
                }
                activeCanvasCount = 0;
            }
            if (keyboard.digit0Key.wasReleasedThisFrame)
            {
                SEManager.Instance.Play(SEPath.DICIDE);
                //data.ModeName = "Uni";
                //FadeManager.Instance.LoadScene("GameScene", 1.0f);
                OpenToBlankWindow("https://unityroom.com/games/universalbaseball_demo");
            }
            if (keyboard.digit1Key.wasReleasedThisFrame)
            {
                SEManager.Instance.Play(SEPath.DICIDE);
                data.mode = DataScriptable.Mode.Normal;
                FadeManager.Instance.LoadScene("GameScene", 1.0f);
            }
            if (keyboard.digit2Key.wasReleasedThisFrame)
            {
                SEManager.Instance.Play(SEPath.DICIDE);
                FadeManager.Instance.LoadScene("NetworkGameScene", 1.0f);
            }
            if (keyboard.oKey.wasPressedThisFrame)
            {
                if (optionCanvas.enabled)
                {
                    SEManager.Instance.Play(SEPath.CANCEL);
                    optionCanvas.enabled = false;
                }
                else
                {
                    SEManager.Instance.Play(SEPath.DICIDE);
                    optionCanvas.enabled = true;
                }
            }
        }
    }

    public async void OnButtonClicked(Button button)
    {
        switch (button.name)
        {
            case "ExitButton":
                if (!data.isEyeMoTActive)
                    return;
                SEManager.Instance.Play(SEPath.CANCEL);
#if UNITY_EDITOR
                UnityEditor.EditorApplication.isPlaying = false;
#else
                    Application.Quit();
#endif
                break;
            case "UniStartButton":
                SEManager.Instance.Play(SEPath.DICIDE);
                data.mode = DataScriptable.Mode.Universal;
                FadeManager.Instance.LoadScene("GameScene", 1.0f);
                // if(data.isUniVersion)
                // {
                //    data.mode = DataScriptable.Mode.Universal;
                //    FadeManager.Instance.LoadScene("GameScene", 1.0f);
                // }
                // else
                //    confirmURLPanel.SetActive(true);
                break;
            case "NormalStartButton":
                SEManager.Instance.Play(SEPath.DICIDE);
                data.mode = DataScriptable.Mode.Normal;
                FadeManager.Instance.LoadScene("GameScene", 1.0f);
                break;
            case "EvaStartButton":
                SEManager.Instance.Play(SEPath.DICIDE);
                data.mode = DataScriptable.Mode.Evaluation;
                FadeManager.Instance.LoadScene("GameScene", 1.0f);
                break;
            case "NetStartButton":
                SEManager.Instance.Play(SEPath.DICIDE);
                data.mode = DataScriptable.Mode.Network;
                FadeManager.Instance.LoadScene("GameScene", 1.0f);
                break;
            case "2PStartButton":
                SEManager.Instance.Play(SEPath.DICIDE);
                data.mode = DataScriptable.Mode.TwoPlayer;
                FadeManager.Instance.LoadScene("GameScene", 1.0f);
                break;
            case "URLReturnButton":
                SEManager.Instance.Play(SEPath.CANCEL);
                confirmURLPanel.SetActive(false);
                break;
            case "URLOKButton":
                SEManager.Instance.Play(SEPath.DICIDE);
                OpenToBlankWindow("https://unityroom.com/games/universalbaseball_demo");
                break;
            case "ShowRankingButton":
                await FindObjectOfType<AppInfoManager>().ShowRanking();
                break;
        }
    }

    public void OnEndlessToggleChanged(bool isOn)
    {
        SEManager.Instance.Play(SEPath.DICIDE);
        data.isEndless = isOn;
    }
}
