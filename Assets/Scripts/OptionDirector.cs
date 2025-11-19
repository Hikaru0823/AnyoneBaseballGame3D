using DG.Tweening;
using KanKikuchi.AudioManager;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using TMPro;
using Unity.VisualScripting;
using Unity.VisualScripting.FullSerializer;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class OptionDirector : MonoBehaviour
{
    [SerializeField] private Image backImage = default;
    [SerializeField] private Panel _optionSelect;
    [SerializeField] private Panel _keyAssignPanel;
    [SerializeField] private Panel _buttonCustomPanel;
    [SerializeField] private Panel _gameCustomPanel;
    [SerializeField] private GameObject selectKeyCodePanel;

    [SerializeField] private GameObject pichTestPanel;
    [SerializeField] private TextMeshProUGUI pichTypeText;
    [SerializeField] private TextMeshProUGUI pichWaitTimeText;
    [SerializeField] private TextMeshProUGUI waitTimeText;
    [SerializeField] private TextMeshProUGUI oneSwichKeyText;
    [SerializeField] private Image pichWaitGaze;

    [SerializeField] private TextMeshProUGUI[] keyCodeTexts;
    [SerializeField] private DataScriptable data;

    [SerializeField] private Image butterPreImage;
    [SerializeField] private Sprite[] butterPreSprirtes;

    SoundsDirector soundsDirector;
    TitleManager titleManager;
    SaveDirector saveDirector;

    int keyIndex = 0;
    int pichIndex = 1;
    string pichType = "Straight";
    float pichWaitTime = 0;
    bool is2PPichTypeSelect = false;

    void Start()
    {
        //ç≈èâÇ…éÊìæ
        soundsDirector = FindObjectOfType<SoundsDirector>();
        titleManager = FindObjectOfType<TitleManager>();
        saveDirector = FindObjectOfType<SaveDirector>();

        for(int i = 0; i < keyCodeTexts.Length; i++)
        {
            keyCodeTexts[i].text = data.KeyCodes[i];
        }
        if(data.isDefaultKey == 1)
        {
            keyCodeTexts[4].text = "SPACE\nENTER\nJOYSTICK";
        }
        waitTimeText.text = data.pichWaitTime.ToString("N0");
    }

    private void FixedUpdate()
    {
        if (is2PPichTypeSelect)
        {
            pichWaitTime += Time.deltaTime;
            pichWaitTimeText.text = (data.pichWaitTime - pichWaitTime).ToString("N1");
            pichWaitGaze.fillAmount = pichWaitTime / data.pichWaitTime;
            if (pichWaitGaze.fillAmount >= 1)
            {
                pichWaitGaze.fillAmount = 0;
                pichWaitTime = 0;
            }
        }
    }

    private void Update()
    {
        var keyboard = Keyboard.current;
        if (keyboard != null)
        {
            if (Input.GetKeyDown(data.KeyCodes[3].ToLower()) && pichTestPanel.activeSelf)
            {
                ChangePichType();
            }

            if ((keyboard.anyKey.wasPressedThisFrame || Input.anyKeyDown) && selectKeyCodePanel.activeSelf)
            {
                foreach (KeyCode code in Enum.GetValues(typeof(KeyCode)))
                {
                    if (Input.GetKeyDown(code))
                    {
                        ChangeKeyCode(code, keyIndex);
                        break;
                    }
                }
            }
        }
    }

    public void ChangeKeyCode(KeyCode code, int index)
    {
        string codeName = "";
        string rawCodeName = code.ToString();
        List<int> insertList = new List<int>();

        for (int i = 0; i < code.ToString().Length; i++)
        {
            if (i == 0)
                continue;

            if (char.IsUpper(rawCodeName[i]) || int.TryParse(rawCodeName[i].ToString(), out var a))
                insertList.Add(i);
        }
        for (int i = 0; i < insertList.Count; i++)
        {
            codeName = rawCodeName.Insert(insertList[i] + i, " ");
            rawCodeName = codeName;
        }

        if (codeName == "")
        {
            data.KeyCodes[index] = code.ToString();
            keyCodeTexts[index].text = code.ToString();
            oneSwichKeyText.text = code.ToString();
        }
        else
        {
            data.KeyCodes[index] = codeName;
            keyCodeTexts[index].text = codeName;
            oneSwichKeyText.text = codeName;
        }
        data.isSelectInputField = false;
        selectKeyCodePanel.SetActive(false);
    }

    private void ChangePichType()
    {
        pichIndex++;
        switch (pichIndex)
        {
            case 1:
                pichType = "Straight";
                break;
            case 2:
                pichType = "Curve";
                break;
            case 3:
                pichType = "Slow";
                pichIndex = 0;
                break;
        }
        pichTypeText.text = pichType;
    }

    public void OnButtonClicked(Button button)
    {
        switch (button.name)
        {
            case "OptionButton":
                SEManager.Instance.Play(SEPath.DICIDE);
                backImage.enabled = true;
                _optionSelect.SetVisible(true);
                break;
            case "GameCustomButton":
                SEManager.Instance.Play(SEPath.DICIDE);
                _gameCustomPanel.SetVisible(true);
                break;
            case "KetAssignButton":
                SEManager.Instance.Play(SEPath.DICIDE);
                _keyAssignPanel.SetVisible(true);
                break;
            case "ButtonCustomButton":
                SEManager.Instance.Play(SEPath.DICIDE);
                _buttonCustomPanel.SetVisible(true);
                break;
            case "ReturnButton":
                SEManager.Instance.Play(SEPath.CANCEL);
                saveDirector.Save();
                _optionSelect.SetVisible(false);
                backImage.enabled = false;
                break;
            case "ReturnToSelectButton":
                SEManager.Instance.Play(SEPath.CANCEL);
                if (GateUI(_buttonCustomPanel) || GateUI(_keyAssignPanel) || GateUI(_gameCustomPanel))
                    _optionSelect.SetVisible(true);
                break;
            case "DefaultPitcherButton":
                SEManager.Instance.Play(SEPath.DICIDE);
                data.KeyCodes[0] = "F";
                data.KeyCodes[1] = "G";
                data.KeyCodes[2] = "H";
                data.KeyCodes[3] = "D";
                keyCodeTexts[0].text = "F";
                keyCodeTexts[1].text = "G";
                keyCodeTexts[2].text = "H";
                keyCodeTexts[3].text = "D";
                oneSwichKeyText.text = "D";
                break;
            case "DefaultButterButton":
                SEManager.Instance.Play(SEPath.DICIDE);
                keyCodeTexts[4].text = "SPACE\nENTER\nJOYSTICK";
                data.isDefaultKey = 1;
                break;
            case "PitcherTestButton":
                SEManager.Instance.Play(SEPath.DICIDE);
                is2PPichTypeSelect = true;
                pichTestPanel.SetActive(true);
                break;
            case "ReturnPicherTestButton":
                SEManager.Instance.Play(SEPath.CANCEL);
                is2PPichTypeSelect = false;
                pichWaitTime = 0;
                pichTestPanel.SetActive(false);
                break;
            case "TimeLeftArrowButton":
                SEManager.Instance.Play(SEPath.DICIDE);
                if (data.pichWaitTime == 1)
                    break;
                data.pichWaitTime -= 1;
                waitTimeText.text = data.pichWaitTime.ToString();
                break;
            case "TimeRightArrowButton":
                SEManager.Instance.Play(SEPath.DICIDE);
                if (data.pichWaitTime == 10)
                    break;
                data.pichWaitTime += 1;
                waitTimeText.text = data.pichWaitTime.ToString();
                break;
            case "LeftButterButton":
                SEManager.Instance.Play(SEPath.DICIDE);
                data.isButterPos = false;
                butterPreImage.sprite = butterPreSprirtes[0];
                break;
            case "RightButterButton":
                SEManager.Instance.Play(SEPath.DICIDE);
                data.isButterPos = true;
                butterPreImage.sprite = butterPreSprirtes[1];
                break;
            case "SwingButtonDefaultButton":
                SEManager.Instance.Play(SEPath.DICIDE);
                foreach (var swingButton in FindObjectsOfType<SwingButton>())
                    swingButton.SetInitPosition();
                break;
        }
    }

    public void ChangeKeyCode(Button button)
    {
        SEManager.Instance.Play(SEPath.DICIDE);
        int index = int.Parse(button.name[0].ToString());        
        keyIndex = index;
        selectKeyCodePanel.SetActive(true);
        data.isSelectInputField = true;
        if (index == 4)
            data.isDefaultKey = 0;
    }

    //äJÇ¢ÇƒÇ¢ÇΩÇÁï¬Ç∂ÇƒÅAtrueÇï‘Ç∑
    private bool GateUI(Panel ui)
    {
        if (!ui.isShowing)
            return false;
        ui.SetVisible(false);
        return true;
    }
}
