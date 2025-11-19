using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ReadyImage : MonoBehaviour
{
    [SerializeField] private Image image;
    [SerializeField] private Image checkImage;
    [SerializeField] private RawImage playerImage;
    [SerializeField] private Sprite initSprite;
    [SerializeField] private Sprite readySprite;
    [SerializeField] private TextMeshProUGUI nameText;
    public Image pitcherImage;
    public Image gazeImage;

    private void Awake()
    {
        Init();
    }

    public void ChangePlayerName(string name)
    {
        nameText.text = name;
    }

    public void ChangePlayerImage(Texture texture)
    {
        if (texture == null)
            return;
        playerImage.enabled = true;
        playerImage.texture = texture;
        gazeImage.fillAmount = 0;
    }

    public void ChangeReady(bool isReady)
    {
        if(isReady)
        { 
            image.sprite = readySprite;
            checkImage.color = Color.green;
        }
        else
        { 
            image.sprite = initSprite;
            checkImage.color = Color.clear;
        }
    }

    public  void ChangePitcher()
    {
        foreach (var image in transform.parent.GetComponentsInChildren<ReadyImage>())
            image.pitcherImage.enabled = false;
        pitcherImage.enabled = true;
    }

    public void Init()
    {
        nameText.text = "-";
        image.sprite = initSprite;
        checkImage.color = Color.clear;
        playerImage.enabled = false;
        pitcherImage.enabled = false;
        gazeImage.fillAmount= 0;
    }
}
