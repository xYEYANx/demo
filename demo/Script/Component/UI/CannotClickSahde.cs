using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class CannotClickSahde : MonoBehaviour, IPointerExitHandler, IPointerEnterHandler
{
    public GameObject dialogBox;
    public void OnPointerEnter(PointerEventData eventData)
    {
        dialogBox.SetActive(true);    
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        dialogBox.SetActive(false);
    }
}
