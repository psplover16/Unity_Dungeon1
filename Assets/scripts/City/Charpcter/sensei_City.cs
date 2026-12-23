using System.Collections;
using System;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.UI;
public class sensei_City : MonoBehaviour
{
    public float checkPlayerDistance;//通用
    public conversationRole conversationRole; //通用
    // 對話文本
    public List<TextAsset> TalkAssestList; //通用
    // 選項文本
    public List<TextAsset> optionAssestList; //通用
    // 對話文本轉成list
    public List<List<string>> allTalkList; //通用
    // 選項文本轉成list
    public List<List<string>> optionList; //通用
    List<Action> optionAct;//通用
    GameObject talkNotice;//通用
    bool optionActBool; //因為會先執行button事件，才會執行 update，所以有 明明關閉物件了，卻仍執行一次的問題  //通用
    // 以下非通用
    public statusValue playerStatusData;
    bool ToDungeon;//準備去地下城
    // 
    void Start()
    {
        // 通用
        talkNotice = transform.Find("talkNotice").gameObject;
        allTalkList = charpcterTalk.instance.conversationText_ToStringList(TalkAssestList);
        optionList = charpcterTalk.instance.conversationText_ToStringList(optionAssestList);
        optionAct = new List<Action>();
        optionAct.Add(option0);
        optionAct.Add(option1);
        optionAct.Add(option2);
        // 若沒有解鎖過 且 歷史紀錄樓層數達到10F，則解鎖技能教學功能
        unlockSkillTrade();

    }

    // Update is called once per frame
    void Update()
    {
        if (charpcterTalk.instance.cantDo)
        {
            return;
        }
        var nearPlayer = charpcterTalk.instance.controllFacePlayer(transform.position,
        checkPlayerDistance, GetComponentInChildren<SpriteRenderer>(), talkNotice
        );
        if (nearPlayer && !ToDungeon)
        {
            if (Input.GetKeyDown(KeyCode.Z) || Input.GetKeyDown(KeyCode.Space))
            {

                if (!charpcterTalk.instance.conversation_SelectOption_UI.activeSelf && !optionActBool)
                {
                    charpcterTalk.instance.start_conversation((int)conversationRole, allTalkList, optionList, null, optionAct);
                }

                optionActBool = false;
            }
        }


    }

    public void option0()
    {
        StartCoroutine(setTelPort_ToDungeon_Option());
    }
    public void option1()
    {
        charpcterTalk.instance.closeConversation();
        optionActBool = true;
    }
    public void option2()
    {
        // 學習技能
        // charpcterTalk.instance.closeConversation();
        // optionActBool = true;
        charpcterTalk.instance.closeConversation();
        setting.instance.changeInventoryObjStatus("TradeSkill");

    }

    void unlockSkillTrade()
    {
        // 若沒有解鎖過 且 歷史紀錄樓層數達到10F，則解鎖技能教學功能
        if (charpcterTalk.instance.cityStatuses.roleStatuses[(int)conversationRole].whichTextIndex == 1)
        {
            if (playerStatusData.MapLV_History >= 10)
            {
                charpcterTalk.instance.cityStatuses.roleStatuses[(int)conversationRole].whichTextIndex = 2;
            }
        }
    }

    IEnumerator setTelPort_ToDungeon_Option()
    {
        // 把原本對話框內的選項全部砍掉
        optionActBool = true;
        charpcterTalk.instance.closeConversation();
        // 新增選項，for迴圈拉最高層數，每個選項 都要有功能
        yield return null;
        var historyMapLV = GameManager.instance.playerBasic_Status.MapLV_History;
        charpcterTalk.instance.conversationUI.transform.Find("talkerIcon").GetComponent<Image>().sprite = charpcterTalk.instance.roleIcon[(int)conversationRole.player];
        for (int i = 1; i <= historyMapLV + 2; i++)
        {
            var obj = Instantiate(charpcterTalk.instance.conversation_Option);
            obj.transform.SetParent(charpcterTalk.instance.optionGroup.transform);
            obj.transform.localScale = new Vector3(1, 1, 1);
            obj.name = (i - 1).ToString(); //int轉str兩種方式
                                           // obj.name = Convert.ToString(i - 1);
            int whichActionKey = new();
            whichActionKey = i;
            // 
            obj.gameObject.SetActive(true);
            if (i < historyMapLV + 2)
            {
                obj.GetComponentInChildren<TMP_Text>().text = "地下" + i + "層";
                obj.GetComponent<Button>().onClick.AddListener(delegate ()
                 {
                     optionActBool = true;
                     GameManager.instance.MapLV = whichActionKey;
                     charpcterTalk.instance.closeConversation();
                     playerController_City.instance.cantDo = true;
                     TransitionManager.instance.transition("city", "dungeon");
                     ToDungeon = true;
                 });
            }
            else if (i == historyMapLV + 2)
            {
                obj.GetComponentInChildren<TMP_Text>().text = "算了,下次再說";
                obj.GetComponent<Button>().onClick.AddListener(delegate ()
                {
                    option1();
                });
            }

        }
        yield return null;
        charpcterTalk.instance.ctrlConversationUI(true);
    }


    // public void option2()
    // {
    //     Debug.Log(2);
    // }
    // public void option3()
    // {
    //     Debug.Log(3);
    // }
}
