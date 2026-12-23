using System.Collections;
using System.Collections.Generic;
using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using TMPro;
public class changeItemStatusVal : MonoBehaviour, IPointerClickHandler
{
    bool willDo;//槌子是否黏在鼠標上
    Vector3 originalPos;
    [Header("抓取物品用(Raycast)")]
    public GameObject item_ParentNode;
    [Header("指定哪個物品，該物品要進行素質變動")]
    public GameObject chosoeItem;

    [Header("全部物品資料")]
    public inventoryBag inventoryBagData;
    // 
    [Header("按下時，setparen不同，讓槌子圖案不會與X 重疊")]
    public Transform buttonDown_transformParent;

    // 
    public statusValue playerStatusData;
    // 
    [Header("基礎價錢")]
    public float basicPrice;
    [Header("浮動倍率，之後要在除以10")]
    public int maxMultiple, minMultiple;
    [Header("金錢顯示處")]
    public GameObject moneyBar;
    int price;
    // 
    [Header("敘述區")]
    public GameObject descriptObj;
    Transform originalTransformParent;

    private void OnEnable()
    {
        var p = Math.Floor(basicPrice * (1 + GameManager.instance.playerBasic_Status.MapLV_History / 10) * UnityEngine.Random.Range(minMultiple, maxMultiple + 1) / 10);
        price = (int)p;
        moneyBar.GetComponent<TMP_Text>().text = p.ToString();
        if (playerStatusData.money >= price)
        {
            descriptObj.GetComponent<TMP_Text>().text = "槌子已經準備好了!隨時可以開始";
        }
        else
        {
            descriptObj.GetComponent<TMP_Text>().text = "臭乞丐,沒錢就別浪費我時間";
        }


    }
    void Start()
    {
        originalPos = transform.position;
        originalTransformParent = transform.parent;
        // willDo=true;
    }

    // Update is called once per frame
    void Update()
    {
        bool enoughMoney = (playerStatusData.money >= price);
        if (!enoughMoney)
        {
            descriptObj.GetComponent<TMP_Text>().text = "臭乞丐,沒錢就別浪費我時間";
        }
        if (Input.GetMouseButtonDown(0))
        {
            //鼠標點擊事件
            PointerEventData pointer = new PointerEventData(EventSystem.current);
            // 設置鼠標位置
            pointer.position = Input.mousePosition;
            // 射線檢測返回結果
            List<RaycastResult> raycastResults = new List<RaycastResult>();
            // 檢測UI
            EventSystem.current.RaycastAll(pointer, raycastResults);


            if (!willDo)
            {
                if (raycastResults[0].gameObject != gameObject)
                {
                    return;
                }
            }

            willDo = !willDo;

            if (enoughMoney)
            {
                if (!willDo)
                {
                    StartCoroutine(changeItemData());
                }
                else
                {
                    transform.SetParent(buttonDown_transformParent);
                    GetComponent<Image>().raycastTarget = false;
                    transform.localScale = new Vector3(0.5f, 0.5f, 1);
                    descriptObj.GetComponent<TMP_Text>().text = "這次一定會成功!";
                }
            }

        }
        if (willDo && enoughMoney)
        {
            transform.position = Input.mousePosition;

        }

    }



    // 扣款

    IEnumerator changeItemData()
    {
        GetComponent<Image>().raycastTarget = true;
        PointerEventData pointer = new PointerEventData(EventSystem.current);
        pointer.position = Input.mousePosition;

        List<RaycastResult> raycastResults = new List<RaycastResult>();
        EventSystem.current.RaycastAll(pointer, raycastResults);
        chosoeItem = null;
        foreach (var item in raycastResults)
        {
            if (item.gameObject.transform.parent)
            {
                if (item.gameObject.transform.parent.parent)
                {
                    if (item.gameObject.transform.parent.parent.gameObject == item_ParentNode)
                    {
                        chosoeItem = item.gameObject;
                    }
                }
            }
        }
        if (chosoeItem != null)
        {
            // 取得指定的物品在背包資料是第幾個
            int getItemKey = new();
            getItemKey = inventoryBagData.itemList.IndexOf(chosoeItem.GetComponent<inventoryDrag>().itemDataNum);
            // 
            #region 
            // 物品的種類及 身上物品種類不同，生成/編輯 物品value是用 身上物品種類,抓取參數value，所以需要轉換
            // 物品的種類
            var itemType = (inventoryBagData.itemList[getItemKey].itemType).ToString();
            // 身上物品種類
            var _itemType = Enum.Parse(typeof(bodyEquipBag.bodyType), itemType);
            #endregion
            // 
            var newItemVal = designItemStatusVal.instance.materializationEquip(
                (int)_itemType,//物品種類
                 GameManager.instance.playerBasic_Status.MapLV_History //歷史最高紀錄當參考點
                 );

            inventoryBagData.itemList[getItemKey].itemAbility = newItemVal.itemAbility;

            inventoryBag_All.instance.controllInventoryBox();
        }
        playerStatusData.money -= price;//扣款
        yield return null;
        GameManager.instance.refreshMoney();
        transform.SetParent(originalTransformParent);
        transform.position = originalPos;
        transform.localScale = new Vector3(1, 1, 1);
        descriptObj.GetComponent<TMP_Text>().text = "完美!!!我猜啦";
    }




    public void OnPointerClick(PointerEventData e)
    {

    }
}
