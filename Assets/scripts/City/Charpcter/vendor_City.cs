using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;
using TMPro;
using UnityEngine.UI;
public class vendor_City : MonoBehaviour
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
        optionAct.Add(option2);
        optionAct.Add(option3);

        var getStatus = City_Special.instance._cityStatus.roleStatuses[(int)conversationRole].getStatus;
        gameObject.SetActive(getStatus);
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
        // var nearPlayer = charpcterTalk.instance.controllFacePlayer(transform.position,
        // checkPlayerDistance, GetComponentInChildren<SpriteRenderer>(), talkNotice
        // );
        var nearPlayer = GameManager.instance.OverlapCircle_Bool(transform.position, checkPlayerDistance, playerLair);
        talkNotice.SetActive(nearPlayer);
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
        setting.instance.changeInventoryObjStatus("senseiTrade");
    }
    public void option1()
    {
        StartCoroutine(afterAddBox(1));
    }
    public void option2()
    {


        StartCoroutine(afterAddBox(2));
    }
    public void option3()
    {
        charpcterTalk.instance.closeConversation();
        optionActBool = true;
    }


    // 
    IEnumerator afterAddBox(int ae)
    {
        // 把原本對話框內的選項全部砍掉
        optionActBool = true;
        charpcterTalk.instance.closeConversation();
        // 新增選項，for迴圈拉最高層數，每個選項 都要有功能
        yield return null;
        var obj = Instantiate(charpcterTalk.instance.conversation_Option);
        obj.transform.SetParent(charpcterTalk.instance.optionGroup.transform);
        obj.transform.localScale = new Vector3(1, 1, 1);
        obj.gameObject.SetActive(true);
        charpcterTalk.instance.conversationUI.transform.Find("talkerIcon").GetComponent<Image>().sprite = charpcterTalk.instance.roleIcon[(int)conversationRole];
        // 
        if (playerStatusData.money >= 10000)
        {
            obj.GetComponentInChildren<TMP_Text>().text = "已經幫你添加完畢!歡迎下次光臨!";
        }
        else
        {
            obj.GetComponentInChildren<TMP_Text>().text = "不好意思,您錢不夠,等您手頭寬裕時,歡迎來消費喔";
        }
        yield return null;

        switch (ae)
        {
            case 1:
                if (playerStatusData.money >= 10000)
                {
                    inventoryBag_All.instance.addInventoryBox_Data();
                    inventoryBag_All.instance.refreshEmptyBox();

                    playerStatusData.money -= 10000;
                }
                break;
            case 2:
                if (playerStatusData.money >= 10000)
                {
                    treasureBox_All.instance.addInventoryBox_Data();
                    treasureBox_All.instance.refreshEmptyBox();
                    playerStatusData.money -= 10000;
                }
                break;
        }
        GameManager.instance.refreshMoney();


        obj.GetComponent<Button>().onClick.AddListener(delegate ()
         {
             option3();
         });

        yield return null;
        charpcterTalk.instance.ctrlConversationUI(true);
    }

    private void OnDrawGizmos()
    {
        //    Gizmos.DrawSphere(transform.position,checkPlayerDistance);
    }
}
