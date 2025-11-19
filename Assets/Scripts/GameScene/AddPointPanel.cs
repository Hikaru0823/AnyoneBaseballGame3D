using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class AddPointPanel : MonoBehaviour
{
    // Start is called before the first frame update
    Image image;
    TextMeshProUGUI text;
    float time;
    bool isTransparentPlus = false;
    bool isTransparentMinus = false;

    private void Start()
    {
        image = GetComponent<Image>();
        text = transform.GetChild(0).GetComponent<TextMeshProUGUI>();
    }
    private void Update()
    {
        if(isTransparentPlus)
        {
            time += Time.deltaTime;
            image.color = new Color(255, 255, 255, time);
            text.color = new Color(255, 255, 255, time);
            if(time > 1)
            {
                transform.DOLocalMove(new Vector3(800, -260, 0), 1).SetEase(Ease.Linear);
                transform.DOScale(new Vector3(0.5f, 0.5f, 0), 1).SetEase(Ease.Linear)
                .OnComplete(() =>
                {
                    isTransparentMinus = true;
                });
                time = 0;
                isTransparentPlus = false;
            }
        }
        if (isTransparentMinus)
        {
            time += Time.deltaTime;
            image.color = new Color(255, 255, 255, 1-time);
            text.color = new Color(255, 255, 255, 1-time);
            if (time > 1)
                Destroy(this);
        }
    }

    public void SetAnimation(int score)
    {
        text = transform.GetChild(0).GetComponent<TextMeshProUGUI>();
        text.text = "+" + score.ToString();
        isTransparentPlus = true;
    }
}
