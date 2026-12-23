using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
public class deleteMode : MonoBehaviour, IPointerClickHandler
{
    // public static deleteMode instance;
    private void OnEnable()
    {
        if (GameController.instance.isFastDelMode)
        {
            transform.GetComponentInChildren<Image>().color = new Color(255, 255, 255, 1f);
        }
        else
        {
            transform.GetComponentInChildren<Image>().color = new Color(255, 255, 255, 0.3f);
        }
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        GameController.instance.isFastDelMode = !GameController.instance.isFastDelMode;
        if (GameController.instance.isFastDelMode)
        {
            transform.GetComponentInChildren<Image>().color = new Color(255, 255, 255, 1f);
        }
        else
        {
            transform.GetComponentInChildren<Image>().color = new Color(255, 255, 255, 0.3f);
        }

    }
}
