using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;
using TMPro;
using UnityEngine.UI;

public class blacksmith_City : MonoBehaviour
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
    LayerMask playerLair;


    void Start()
    {
        // 通用
        talkNotice = transform.Find("talkNotice").gameObject;
        allTalkList = charpcterTalk.instance.conversationText_ToStringList(TalkAssestList);
        optionList = charpcterTalk.instance.conversationText_ToStringList(optionAssestList);
        optionAct = new List<Action>();
        optionAct.Add(option0);
        optionAct.Add(option1);



        // 
        playerLair = LayerMask.GetMask("Player");
    }

    // Update is called once per frame
    void Update()
    {
        if (charpcterTalk.instance.cantDo)
        {
            return;
        }

        var nearPlayer = GameManager.instance.OverlapCircle_Bool(transform.position, checkPlayerDistance, playerLair);
        talkNotice.SetActive(nearPlayer);
        GetComponent<Animator>().SetBool("player_near", nearPlayer);
        if (nearPlayer)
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
        charpcterTalk.instance.closeConversation();
        setting.instance.changeInventoryObjStatus("blackSmith");
    }
    public void option1()
    {
        charpcterTalk.instance.closeConversation();
        optionActBool = true;
    }
    private void OnDrawGizmos()
    {
        //    Gizmos.DrawSphere(transform.position,checkPlayerDistance);
    }
}
