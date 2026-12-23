using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System;
public class skillTradeManager : MonoBehaviour
{
    public static skillTradeManager instance;
    public skillData _skillData;
    public skillGetStatus _skillGetStatus;
    public statusValue playerStatus;
    [Header("放要用來生成技能買賣圖片的")]
    public GameObject skillIconBox;
    [Header("技能生成處")]
    public GameObject skillIconBox_InstantiatePos;
    public GameObject moneyText;
    public GameObject descript;
    [Header("購買技能的按鈕")]
    public GameObject buyButton;
    [Header("當技能被買走時，顯示啥顏色")]
    public Color sold_color;
    public Color white;
    public Color cantBuyColor;

    [Header("技能被選定時")]
    public Color skillChoose;
    public Sprite emptyBoxSprite;
    public Sprite UIDefault;
    public GameObject chooseObj;
    public int chooseObjNum;

    [Header("技能在拖曳的時候，要放到哪個層級")]//棄用
    public Transform skillTradeDrag;
    // 
    bool canBuy; //購買按鈕是否能購買
    // 
    private void Awake()
    {
        instance = this;
    }

    private void OnEnable()
    {
        // 生成技能
        if (
            skillIconBox_InstantiatePos.transform.childCount < _skillData.AllSkillData.Count
        )
        {
            instantiateIconBox();
        }
        // DOM技能
        else
        {
            domIcomBox();
        }
        descript.GetComponentInParent<TMP_Text>().text = "你想學什麼技能呢??";
        moneyText.GetComponentInParent<TMP_Text>().text = "";
        chooseObj = null;
        chooseObjNum = 0;

        // 最後
        refreshBuyButtonImg();//刷新按鈕顏色，判斷是否有chooseObj
    }

    void instantiateIconBox()
    {
        for (int i = 0; i < _skillData.AllSkillData.Count; i++)
        {
            var obj = Instantiate(skillIconBox);
            obj.transform.SetParent(skillIconBox_InstantiatePos.transform);
            obj.transform.Find("Image").GetComponent<Image>().sprite = _skillData.AllSkillData[i].sprite;
            obj.GetComponentInChildren<skillTrade_drag_descript>().sold = _skillGetStatus.AllSkill[i].getStatus;
            obj.GetComponentInChildren<skillTrade_drag_descript>().skillNum = i;
            obj.GetComponentInChildren<skillTrade_drag_descript>().descriptContentPos = descript;
            obj.GetComponentInChildren<skillTrade_drag_descript>().moneyPos = moneyText;

            // skillName
            if (_skillGetStatus.AllSkill[i].getStatus)
            {
                obj.transform.Find("Image").GetComponent<Image>().color = sold_color;
            }
        }
    }

    void domIcomBox()
    {
        for (int i = 0; i < _skillData.AllSkillData.Count; i++)
        {
            var obj = skillIconBox_InstantiatePos.transform.GetChild(i);
            obj.GetComponentInChildren<skillTrade_drag_descript>().sold = _skillGetStatus.AllSkill[i].getStatus;
            obj.GetComponentInChildren<skillTrade_drag_descript>().skillNum = i;
            // obj.GetComponentInChildren<skillTrade_drag_descript>().descriptContentPos = descript; 再生成時 已經添加
            // 
            if (_skillGetStatus.AllSkill[i].getStatus)
            {
                obj.transform.Find("Image").GetComponent<Image>().color = sold_color;
            }
            else
            {
                obj.transform.Find("Image").GetComponent<Image>().color = white;
            }
        }
    }

    public void refreshSkillChoose(GameObject obj, int num)
    {
        //         public Color skillChoose;
        // public Sprite emptyBoxSprite;
        // public Sprite UIDefault;
        // public GameObject chooseObj;
        if (chooseObj)
        {
            chooseObj.transform.parent.GetComponent<Image>().sprite = emptyBoxSprite;
            chooseObj.transform.parent.GetComponent<Image>().color = white;
        }
        obj.transform.parent.GetComponent<Image>().sprite = UIDefault;
        obj.transform.parent.GetComponent<Image>().color = skillChoose;
        chooseObj = obj;
        chooseObjNum = num;

        refreshBuyButtonImg();
    }



    // 購買技能的button的圖片 變色(提示使用者是否可以購買)
    void refreshBuyButtonImg()
    {
        // 判斷是否有選中
        // 判斷選中的是否 已經有了
        // 判斷選中的，錢夠不夠
        buyButton.GetComponent<Image>().color = cantBuyColor;
        canBuy = false;
        if (chooseObj)
        {
            if (!_skillGetStatus.AllSkill[chooseObjNum].getStatus)
            {
                if (_skillData.AllSkillData[chooseObjNum].price <= playerStatus.money)
                {
                    buyButton.GetComponent<Image>().color = white;
                    canBuy = true;
                }
            }
        }

    }

    // 購買技能
    public void buySkill()
    {
        if (canBuy)
        {
            _skillGetStatus.AllSkill[chooseObjNum].getStatus = true;
            playerStatus.money -= _skillData.AllSkillData[chooseObjNum].price;
            // 
            refreshBuyButtonImg();
            // playerStatus_Skill.instance.hotKeyDataToPic_skill(); //讓skill狀態有圖
            domIcomBox();
            GameManager.instance.refreshMoney();
            inventoryBag_Skill.instance.turnOnOff_InventoryBagSkil(); //讓bag的圖消失
            totalBasicStatus.instance.changeStatus();
        }
    }





}
