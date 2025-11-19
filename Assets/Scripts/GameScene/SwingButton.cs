using System.Collections;
using DG.Tweening;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using System.Threading;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;

public class SwingButton : MonoBehaviour
{
    [SerializeField] private GameObject swingEffect;
    [SerializeField] private DataScriptable data;
    [SerializeField] private float targetPos;
    [SerializeField] private bool isRight;
    private Vector3 _initPosR = new Vector3(420, -173, 0);
    private Vector3 _initPosL = new Vector3(-420, -173, 0);

    private bool _isTrace = false;
    bool isPointEnter = false;
    public Vector3 modifiedSwingButterPos;
    Coroutine setEffectRoutine;

    void Awake()
    {
        if (isRight)
            transform.parent.localPosition = StringToVector3(data.swingButtonPosR);
        else
            transform.parent.localPosition = StringToVector3(data.swingButtonPosL);
        modifiedSwingButterPos = transform.position;
        swingEffect.SetActive(false);
        this.GetComponent<Image>().color = new Color(255, 255, 255, 1f);
        // if (!data.isEyeMoTActive && SceneManager.GetActiveScene().name != "TitleScene")
        //     GetComponent<EventTrigger>().enabled = false;
    }

    private void Update()
    {
        if (_isTrace)
        {
            Pointer pointer = Pointer.current;

            if (pointer != null)
            {
                Vector2 position = pointer.position.ReadValue();
                transform.parent.transform.position = position;
            }
        }
    }

    public void OnEnter()
    {
        Debug.Log("a");
        if(SceneManager.GetActiveScene().name == "TitleScene")
        {
            return;
        }

        GameObject.FindObjectOfType<GameManager>().ButtonPressed();
        isPointEnter = true;
        this.GetComponent<Image>().color = new Color(255, 255, 255, 0.2f);
        swingEffect.SetActive(true);
        setEffectRoutine = StartCoroutine(SetEffect());
    }

    public void OnExit()
    {
        if (/*!data.isEyeMoTActive ||*/ SceneManager.GetActiveScene().name == "TitleScene")
            return;
        isPointEnter = false;
        this.GetComponent<Image>().color = new Color(255, 255, 255, 1f);
        if (setEffectRoutine != null)
            StopCoroutine(setEffectRoutine);
        swingEffect.SetActive(false);
    }

    public void OnPointerDown()
    {
        if (SceneManager.GetActiveScene().name == "TitleScene")
        {
            if(_isTrace)
            {
                _isTrace = false;
                if (isRight)
                    data.swingButtonPosR = transform.parent.localPosition.ToString();
                else
                    data.swingButtonPosL = transform.parent.localPosition.ToString();
            }
            else
            {
                _isTrace = true;
            }
        }
    }

    //�L�[�{�[�h�E�N���b�N�ɓ���
    public void OnPress()
    {
        if (!isPointEnter)
        {
            if(setEffectRoutine != null)
                StopCoroutine(setEffectRoutine);
            this.GetComponent<Image>().color = new Color(255, 255, 255, 0.2f);
            swingEffect.SetActive(true);
            setEffectRoutine = StartCoroutine(SetEffect());
        }
    }

    IEnumerator SetEffect()
    {
        yield return new WaitForSeconds(0.1f);
        swingEffect.SetActive(false);
        if(!isPointEnter)
            this.GetComponent<Image>().color = new Color(255, 255, 255, 1f);
    }

    public void SetInitPosition()
    {
        if (isRight)
        { 
            transform.parent.localPosition = _initPosR;
            data.swingButtonPosR = transform.parent.localPosition.ToString();
        }
        else
        { 
            transform.parent.localPosition = _initPosL;
            data.swingButtonPosL = transform.parent.localPosition.ToString();
        }
    }

    public static Vector3 StringToVector3(string sVector)
    {
        // Remove the parentheses
        if (sVector.StartsWith("(") && sVector.EndsWith(")"))
        {
            sVector = sVector.Substring(1, sVector.Length - 2);
        }

        // split the items
        string[] sArray = sVector.Split(',');

        // store as a Vector3
        Vector3 result = new Vector3(
            float.Parse(sArray[0]),
            float.Parse(sArray[1]),
            float.Parse(sArray[2]));

        return result;
    }
}
