using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class skillDrag : MonoBehaviour, IBeginDragHandler,
      IDragHandler,
      IEndDragHandler
{

    public skillGetStatus skill_GetStatus;
    [Header("該技能在 skillGetStatus 是第幾個?")]
    public int skillDataNum;
    public Transform originalPos;
    public Transform startDragPos;
    public int skillPageIndex;

    private void Start()
    {

        startDragPos = GameObject.Find("InvertoryMenu").transform;
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        originalPos = transform.parent;
        skillPageIndex = transform.GetSiblingIndex();
        transform.parent.GetComponent<GridLayoutGroup>().enabled = false;
        GetComponent<Image>().raycastTarget = false;
        transform.SetParent(startDragPos);
    }

    public void OnDrag(PointerEventData eventData)
    {
        transform.position = eventData.position;

        if (eventData.pointerCurrentRaycast.gameObject.CompareTag("skillBox"))
        {
            // Debug.Log(eventData.pointerCurrentRaycast.gameObject.name);
        }
    }

    // private readonly Dictionary<char, KeyCode> _keycodeCache = new Dictionary<char, KeyCode>();
    private KeyCode GetKeyCode(string character)
    {
        KeyCode code = (KeyCode)Enum.Parse(typeof(KeyCode), character);
        return code;
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        // transform.position = eventData.position;
        transform.SetParent(originalPos);
        transform.SetSiblingIndex(skillPageIndex);
        GetComponent<Image>().raycastTarget = true;
        transform.parent.GetComponent<GridLayoutGroup>().enabled = true;
        // 
        if (eventData.pointerCurrentRaycast.gameObject.CompareTag("skillBox"))
        {
            // Debug.Log(eventData.pointerCurrentRaycast.gameObject.name); //Q
            // 1.清掉 資料檔裡面全部含有該快捷鍵的資料
            clearAllSkillHotkey(
                (KeyCode)(GetKeyCode(eventData.pointerCurrentRaycast.gameObject.name))
            );
            // 2.添加資料
            skill_GetStatus.AllSkill[skillDataNum].hotKey = (KeyCode)(
                GetKeyCode(eventData.pointerCurrentRaycast.gameObject.name)
            );
            playerStatus_Skill.instance.hotKeyDataToPic_skill(); //讓skill狀態有圖
            inventoryBag_Skill.instance.turnOnOff_InventoryBagSkil(); //讓bag的圖消失
        }


    }

    public void clearAllSkillHotkey(KeyCode keycode)
    {
        for (int i = 0; i < skill_GetStatus.AllSkill.Count; i++)
        {
            if (skill_GetStatus.AllSkill[i].hotKey == keycode)
            {
                skill_GetStatus.AllSkill[i].hotKey = KeyCode.None;
            }
        }
    }
}
