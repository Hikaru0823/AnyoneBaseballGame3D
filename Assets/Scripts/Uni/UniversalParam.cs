using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class UniversalParam : MonoBehaviour
{
    [SerializeField] DataScriptable data;
    [SerializeField] TMP_Text timeText;
    [SerializeField] TMP_Text AVText;
    float time = 20.0f;
    bool isStart = false;
    PitchManager targetBoard;
    void Start()
    {
        if(data.mode != DataScriptable.Mode.Universal)
        {
            this.gameObject.SetActive(false);
            return;
        }
        targetBoard = FindObjectOfType<PitchManager>();
        AVText.text = $"{data.angularVelocity * 50:F0}";
        Init();
    }

    void OnEnable()
    {
        Init();
    }

    void Update()
    {
        if (isStart)
        {
            time -= Time.deltaTime;
            timeText.text = $"{time:F1}";
            if(time <= 0.0f)
            {
                time = 0.0f;
                timeText.text = $"{time:F1}";
                timeText.color = Color.red;
                isStart = false;
            }   
        }
    }

    public void Init()
    {
        time = 20.0f;
        timeText.text = "20.0";
        timeText.color = Color.white;
        isStart = true;
    }

    public void OnButtonClickd(bool isUp)
    {
        if (isUp)
        {
            targetBoard.angularVelocity += 0.1f;
            data.angularVelocity = targetBoard.angularVelocity;
            AVText.text = $"{int.Parse(AVText.text) + 5}";
        }
        else
        {
            targetBoard.angularVelocity -= 0.1f;
            data.angularVelocity = targetBoard.angularVelocity;
            AVText.text = $"{int.Parse(AVText.text) - 5}";
        }
    }
}
