using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;
using UnityEngine.UI;
using UnityEngine.EventSystems;
public class conversation_selectOptionGroup : MonoBehaviour
{
    GameObject lastselect;
    // public float pressDownTime;
    [Header("每幾秒落下一個")]
    public float pressScrollDown_Speed;
    float pressScrollDown_Speed_now;

    [Header("按下多久才能觸發快速掉下")]
    public float pressScrollDown_Time;
    float pressScrollDown_Time_now;

    bool pauseKeyBoardNavigation;



    private void OnEnable()
    {
        // lastselect = new GameObject();
        // 一開啟時，預設是第一個選項
        EventSystem.current.SetSelectedGameObject(transform.GetChild(0).gameObject);
        GetComponent<RectTransform>().anchoredPosition = new Vector2(0, 0);
        // 
    }
    private void Start()
    {

    }
    void Update()
    {
        focusOption(); //讓對話選項一訂有一個處於焦點狀態
        ctrlNavigationOpen(); //滑鼠有動作時，鍵盤功能禁止，達到可以快速找選項 及 可以用鍵盤選擇選項 的功能
        if (pauseKeyBoardNavigation)
        {
            return;
        }
        chooseOption_withKeyboard(); //鍵盤上下 可以移動選項焦點
        ctrlScroll(); //控制scrollBar POSY，讓鍵盤上下時，仍可以看到選項
    }

    void focusOption()
    {
        // 讓選項隨時處於焦點狀態
        // EventSystem.current.currentSelectedGameObject.transform.parent==transform
        if (EventSystem.current.currentSelectedGameObject == null)
        {
            EventSystem.current.SetSelectedGameObject(lastselect);
        }
        else
        {
            lastselect = EventSystem.current.currentSelectedGameObject;
        }
    }

    void ctrlNavigationOpen()
    {
        if (Input.GetMouseButton(0))
        {
            pauseKeyBoardNavigation = true;
        }
        else if (Input.GetMouseButtonDown(0))
        {
            pauseKeyBoardNavigation = true;
        }
        else if (Input.GetButtonDown("Vertical"))
        {
            pauseKeyBoardNavigation = false;
        }

    }

    void chooseOption_withKeyboard()
    {
        // 自製導航，unity的button上的navigation，若button長短差很多會有問題
        if (Input.GetMouseButtonDown(0))
        {
            //   滑鼠點了，要讓他暫時失效
            return;
        }
        if (Input.GetButtonDown("Vertical"))
        {
            ctrlChooseOption();
        }
        if (Input.GetButton("Vertical"))
        {
            pressScrollDown_Time_now -= Time.deltaTime;
            if (pressScrollDown_Time_now > 0)
            {
                return;
            }

            // 
            pressScrollDown_Speed_now += Time.deltaTime;
            if (pressScrollDown_Speed_now > pressScrollDown_Speed)
            {
                ctrlChooseOption();
            }


        }
        else
        {
            pressScrollDown_Time_now = pressScrollDown_Time;
        }


        // pressScrollDown_Speed
    }


    void ctrlChooseOption()
    {
        pressScrollDown_Speed_now = 0;
        var lastNum = Int32.Parse(lastselect.name);
        var inputNum = (int)Input.GetAxisRaw("Vertical");

        int calc = lastNum + inputNum * -1;
        if (calc < 0)
        {
            calc = 0;
        }
        else if (calc > transform.childCount - 1)
        {
            calc = transform.childCount - 1;
        }
        EventSystem.current.SetSelectedGameObject(transform.GetChild(calc).gameObject);
    }





    void ctrlScroll()
    {
        var contentHeight = transform.GetChild(0).GetComponent<RectTransform>().sizeDelta.y;
        var spacing = GetComponent<VerticalLayoutGroup>().spacing;
        var SiblingIndex = EventSystem.current.currentSelectedGameObject.transform.GetSiblingIndex(); //selected在選項群組第幾個 //0 1 2 3 4 5 6



        if (SiblingIndex <= 3)
        {
            GetComponent<RectTransform>().anchoredPosition = new Vector2(0, 0);
        }
        else
        {
            Vector2 tmp = new Vector2(0, 0);
            var calcReactPos = contentHeight + (contentHeight + spacing) * (SiblingIndex - 4);
            tmp.y = calcReactPos;
            GetComponent<RectTransform>().anchoredPosition = tmp;
        }
    }

    private void OnDisable()
    {
        int childCount = transform.childCount;
        for (int i = 0; i < childCount; i++)
        {
            Destroy(transform.GetChild(i).gameObject);
        }

        lastselect = null;
    }
}
