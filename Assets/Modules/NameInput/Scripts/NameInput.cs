using Fusion;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class NameInput : MonoBehaviour
{
    [SerializeField] private DataScriptable _data;
    [SerializeField] public TextMeshProUGUI nameText = default;
    [SerializeField] private NamePanel namePanel = default;
    [SerializeField] private NickName nickName = default;
    [SerializeField] private GameObject NamePanel;
    //private TitleDirector titleDirector = default;

    private void Start()
    {
        //シーンが切り替わった時に呼ばれるメソッドを登録
        SceneManager.activeSceneChanged += OnActiveSceneChanged;
    }

    public void OnActiveSceneChanged(Scene prevScene, Scene nextScene)
    {
        if (nextScene.name == "TitleScene")
            transform.parent.GetComponent<Canvas>().enabled = true;
    }

    public void OnNameChanged(string newName)
    {
        nickName.Set_Value(newName);
    }

    public void Init(string currentName)
    {
        this.nameText.text = currentName;
        this.namePanel.Init(currentName);
        NamePanel.SetActive(false);
    }

    public void OnButtonClicked(Button button)
    {
        switch (button.name)
        {
            case "StartButton":

                this.transform.SetAsLastSibling();
                SetActive_PanelController(true);
                _data.isSelectInputField = true;
                if (_data.mode == DataScriptable.Mode.Network)
                {
                    var runner = FindObjectOfType<NetworkRunner>();
                    if (runner.IsRunning)
                    {
                        var obj = PlayerRegister.GetPlayer(runner.LocalPlayer);
                        if(obj.isReady)
                        {
                            obj.isReady = false;
                            obj.RPC_IsReadyChanged();
                        }
                    }
                }
                break;

            default:
                break;
        }
    }

    public void SetActive_PanelController(bool is_active)
    {
        NamePanel.SetActive(is_active);
    }
}
