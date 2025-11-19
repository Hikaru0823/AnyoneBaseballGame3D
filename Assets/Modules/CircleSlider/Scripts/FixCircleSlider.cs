using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class FixCircleSlider : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    [SerializeField] private GameObject circleSlider; 
    public void OnPointerEnter(PointerEventData eventData)
    {
        circleSlider.GetComponent<CircleSlider>().CircleEnter();
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        circleSlider.GetComponent<CircleSlider>().CircleExit();
    }
}
