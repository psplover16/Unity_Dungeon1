using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class basicStatus : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
//
// IPointerClickHandler, IBeginDragHandler, IDragHandler, IEndDragHandler
{
    // scrollView 與  eventTrigger互衝，不能互用，解決方式:scrollView下，不用eventTrigger,改用腳本觸發的方式，觸發特定項目

    // public ScrollRect Scroll;
    private void Update() { }

    public void OnPointerEnter(PointerEventData eventData)
    {
        switch (gameObject.name)
        {
            case "lightPower":
                transform.Find("num").gameObject.SetActive(true);
                break;
            case "recover":
                transform.Find("num").gameObject.SetActive(true);
                break;
            case "hard":
                transform.Find("num").gameObject.SetActive(true);
                break;
            case "damageUp":
                transform.Find("num").gameObject.SetActive(true);
                break;
            case "attackSpeedUp":
                transform.Find("num").gameObject.SetActive(true);
                break;
            case "moveSpeedUp":
                transform.Find("num").gameObject.SetActive(true);
                break;
            case "Kishin":
                transform.Find("num").gameObject.SetActive(true);
                break;
            case "sneak":
                transform.Find("num").gameObject.SetActive(true);
                break;
            default:
                break;
        }
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        switch (gameObject.name)
        {
            case "lightPower":
                transform.Find("num").gameObject.SetActive(false);
                break;
            case "recover":
                transform.Find("num").gameObject.SetActive(false);
                break;
            case "hard":
                transform.Find("num").gameObject.SetActive(false);
                break;
            case "damageUp":
                transform.Find("num").gameObject.SetActive(false);

                break;
            case "attackSpeedUp":
                transform.Find("num").gameObject.SetActive(false);
                break;
            case "moveSpeedUp":
                transform.Find("num").gameObject.SetActive(false);
                break;
            case "Kishin":
                transform.Find("num").gameObject.SetActive(false);
                break;
            case "sneak":
                transform.Find("num").gameObject.SetActive(false);
                break;

            default:
                break;
        }
    }

    // public void OnPointerClick(PointerEventData eventData)
    // {
    //     // Scroll.OnPointerClick(eventData);
    // }
    // public void OnDrag(PointerEventData eventData)
    // {
    //     Scroll.OnDrag(eventData);
    // }

    // public void OnBeginDrag(PointerEventData eventData)
    // {
    //     Scroll.OnBeginDrag(eventData);
    // }

    // public void OnEndDrag(PointerEventData eventData)
    // {
    //     Scroll.OnEndDrag(eventData);
    // }




}
