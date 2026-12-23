using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class playerStatus_Skill_Each
    : MonoBehaviour,
      IPointerClickHandler,
      IBeginDragHandler,
      IDragHandler,
      IEndDragHandler
{
    [Header("雙擊時間")]
    public float minTime;

    [Header("技能資料")]
    public skillGetStatus skill_GetStatus;
    float timeNow;

    public Transform originalPos;
    public Transform startDragPos;
    public int skillPageIndex;

    [Header("背包裡面技能存放處")]
    public GameObject inventoryBagSkillParentPos;

    [Header("該技能在 skillGetStatus 是第幾個?")]
    public int skillDataNum;

    void Start()
    {
        startDragPos = GameObject.Find("InvertoryMenu").transform;
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        // Debug.Log(eventData);
        if (timeNow > 0)
        {
            cancelSkillHotKey(GetKeyCode(gameObject.name));
        }
        timeNow = minTime;
    }

    void Update()
    {
        if (timeNow > 0)
        {
            timeNow -= Time.deltaTime;
        }
    }

    private KeyCode GetKeyCode(string character)
    {
        KeyCode code = (KeyCode)Enum.Parse(typeof(KeyCode), character);
        return code;
    }

    void cancelSkillHotKey(KeyCode keycode)
    {
        for (int i = 0; i < skill_GetStatus.AllSkill.Count; i++)
        {
            if (skill_GetStatus.AllSkill[i].hotKey == keycode)
            {
                skill_GetStatus.AllSkill[i].hotKey = KeyCode.None;
            }
        }
        playerStatus_Skill.instance.hotKeyDataToPic_skill(); //讓skill狀態有圖
        inventoryBag_Skill.instance.turnOnOff_InventoryBagSkil(); //讓bag的圖消失
    }

    //
    //
    //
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
        // Debug.Log(transform.Find("Image").gameObject.activeSelf);
        transform.position = eventData.position;
        // Debug.Log(eventData.pointerCurrentRaycast.gameObject.name);
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        // 把技能丟到背包
        if (eventData.pointerCurrentRaycast.gameObject == inventoryBagSkillParentPos)
        {
            // 清掉 資料檔裡面全部含有該快捷鍵的資料
            clearAllSkillHotkey((KeyCode)(GetKeyCode(gameObject.name)));
        }
        else if (eventData.pointerCurrentRaycast.gameObject.CompareTag("skillBox"))
        {
            // skillDataNum
            KeyCode thisKey = skill_GetStatus.AllSkill[skillDataNum].hotKey; //自己的keycode
            KeyCode thatKey =
                skill_GetStatus.AllSkill[
                    eventData.pointerCurrentRaycast.gameObject.GetComponent<playerStatus_Skill_Each>().skillDataNum
                ].hotKey; //要交換的技能的排序
            // 1.對象技能格有技能
            if (
                eventData.pointerCurrentRaycast.gameObject.transform.GetChild(
                    0
                ).gameObject.activeSelf
            )
            {
                skill_GetStatus.AllSkill[skillDataNum].hotKey = thatKey; //自己熱鍵變成對象熱鍵
                skill_GetStatus.AllSkill[
                    eventData.pointerCurrentRaycast.gameObject.GetComponent<playerStatus_Skill_Each>().skillDataNum
                ].hotKey = thisKey; //對象熱鍵變成自己熱鍵
            }
            else
            {
                skill_GetStatus.AllSkill[skillDataNum].hotKey = (KeyCode)(
                    GetKeyCode(eventData.pointerCurrentRaycast.gameObject.name)
                ); //自己熱鍵變成空鍵盤格子上的文字

                // skillData.AllSkill[
                //     eventData.pointerCurrentRaycast.gameObject.GetComponent<playerStatus_Skill_Each>().skillDataNum
                // ].hotKey = thisKey;
            }
            // 技能組hotkey交換





            // 1.清掉 資料檔裡面全部含有該快捷鍵的資料
            // clearAllSkillHotkey(
            //     (KeyCode)(GetKeyCode(eventData.pointerCurrentRaycast.gameObject.name))
            // );
            // 2.添加資料
            // skillData.AllSkill[skillDataNum].hotKey = (KeyCode)(
            //     GetKeyCode(eventData.pointerCurrentRaycast.gameObject.name)
            // );
        }
        // transform.position = eventData.position;
        transform.SetParent(originalPos);
        transform.SetSiblingIndex(skillPageIndex);
        transform.parent.GetComponent<GridLayoutGroup>().enabled = true;
        GetComponent<Image>().raycastTarget = true;
        playerStatus_Skill.instance.hotKeyDataToPic_skill(); //讓skill狀態有圖
        inventoryBag_Skill.instance.turnOnOff_InventoryBagSkil(); //讓bag的圖消失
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
