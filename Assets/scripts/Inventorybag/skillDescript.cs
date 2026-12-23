using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

using TMPro;

public class skillDescript
    : MonoBehaviour,
      IPointerEnterHandler, //hover
      IPointerMoveHandler,
      IPointerExitHandler

{
    public GameObject descriptText;
    public skillData skill_Data;

    [Header("該技能在 skillGetStatus 是第幾個?")]
    public int skillDataNum;


    private void Start()
    {
        // descriptText = GameObject.Find("SkillDescriptText");

    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        // if (eventData.pointerCurrentRaycast.gameObject.transform.parent == transform)
        // {
        //     int t = eventData.pointerCurrentRaycast.gameObject.GetComponent<skillDrag>().skillDataNum;
        //     descriptText.GetComponent<TMP_Text>().text = skillData.AllSkill[t].descript;
        // }else{
        //     descriptText.GetComponent<TMP_Text>().text = "";
        // }

    }
    public void OnPointerMove(PointerEventData eventData)
    {

        if (eventData.pointerCurrentRaycast.gameObject.transform.parent == transform)
        {
            int t = eventData.pointerCurrentRaycast.gameObject.GetComponent<skillDrag>().skillDataNum;
            descriptText.GetComponent<TMP_Text>().text = skill_Data.AllSkillData[t].descript;
        }else{
            descriptText.GetComponent<TMP_Text>().text = "";
        }
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        
    }
}
