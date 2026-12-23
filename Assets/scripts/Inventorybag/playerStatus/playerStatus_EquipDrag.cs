using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using System;

public class playerStatus_EquipDrag
    : MonoBehaviour,
      IBeginDragHandler,
      IDragHandler,
      IEndDragHandler
{
    public Transform originalParent;
    public Vector2 originalPos;
    public Transform startDragPos;

    [Header("全部物品資料")]
    public inventoryBag inventoryBagData;

    [Header("身上物品資料")]
    public bodyEquipBag bodyEquipBagData;

    [Header("拖曳到背包位置的節點")]
    public GameObject inventoryBagPos;
    string itemType; //物品是哪個種類

    void Start()
    {
        itemType = transform.parent.name;
        startDragPos = GameObject.Find("InvertoryMenu").transform;
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        originalParent = transform.parent;
        originalPos = transform.position;

        GetComponent<Image>().raycastTarget = false;
        transform.SetParent(startDragPos);
    }

    public void OnDrag(PointerEventData eventData)
    {
        // Debug.Log(eventData.pointerCurrentRaycast.gameObject.name);
        transform.position = eventData.position;
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        // // 放為背包位置
        // // 回歸原位(父層位置)
        transform.SetParent(originalParent);
        transform.position = originalPos;
        GetComponent<Image>().raycastTarget = true;

        GameObject rayCastObj = eventData.pointerCurrentRaycast.gameObject;
        // 身上物品是資料第幾個
        var bodyItemtype = (bodyEquipBag.bodyType)Enum.Parse(
            typeof(bodyEquipBag.bodyType),
            transform.parent.name
        );

        if (
            (rayCastObj.name == "Image")
            && (rayCastObj.transform.parent.parent.parent.parent.gameObject == inventoryBagPos)
        )
        {
            // Debug.Log("與背包的東西交換位置");
            // 背包物品
            var bagItem = rayCastObj.GetComponent<inventoryDrag>().itemDataNum;
            // Debug.Log((bodyEquipBagData.bodyitemList[(int)bodyItemtype].itemType).ToString()); //身上物品種類
            // Debug.Log(rayCastObj.transform.parent.name); //背包物品種類
            // inventoryBagData.itemList[
            //     rayCastObj.GetComponent<inventoryDrag>().itemDataNum
            // ];
            // 種類要相同
            if (
            (bodyEquipBagData.bodyitemList[(int)bodyItemtype].itemType).ToString() !=
            rayCastObj.transform.parent.name
            )
            {
                return;
            }
            // 背包物品 變成 身上物品
            inventoryBagData.itemList[inventoryBagData.itemList.IndexOf(bagItem)] =
                bodyEquipBagData.bodyitemList[(int)bodyItemtype];
            // 身上物品 變成 背包物品
            bodyEquipBagData.bodyitemList[(int)bodyItemtype] = bagItem;

            inventoryBag_All.instance.controllInventoryBox();
            playerStatus_Equip.instance.refreshEquip();
            playerStatusTotalVal_Calc.instance.refresh_Equip_PlayerStatusVal();
        }
        else if ((rayCastObj == inventoryBagPos))
        {
            // Debug.Log("丟到背包裡,要判斷身上有無空位");

            //  1.背包必須有空位，先判斷格子是否為空
            if (inventoryBagData.boxNum > inventoryBagData.itemList.Count)
            {

                var tmpitem = bodyEquipBagData.bodyitemList[(int)bodyItemtype];


                itemModel targetData = JsonUtility.FromJson<itemModel>(JsonUtility.ToJson(tmpitem));


                itemModel toBag = new itemModel();
                toBag = targetData;
                inventoryBagData.itemList.Add(toBag);
                // 身上物品 複製到 背包物品


                //0702
                // 身上物品 清空
                // var tmpitem=new itemModel();
                // tmpitem.itemType=equipList.types.empty;
                // itemAbility
                // bodyEquipBagData.bodyitemList[(int)bodyItemtype] = new itemModel();

                tmpitem.itemName = "";
                tmpitem.itemType = equipList.types.empty;
                tmpitem.itemSprite = null;
                tmpitem.color = new Color();
                for (int j = 0; j < tmpitem.itemAbility.Count; j++)
                {
                    tmpitem.itemAbility[j].val = 0;
                }
            }

            inventoryBag_All.instance.controllInventoryBox();
            playerStatus_Equip.instance.refreshEquip();
            playerStatusTotalVal_Calc.instance.refresh_Equip_PlayerStatusVal();
        }
        else if (
            (rayCastObj.name == "emptyBox_Inventory")
            && (rayCastObj.transform.parent.parent.parent.gameObject == inventoryBagPos)
        )
        {
            // Debug.Log("丟到空格子");
        }

        // playerStatus_Skill.instance.hotKeyDataToPic_skill(); //讓skill狀態有圖
        // inventoryBag_Skill.instance.turnOnOff_InventoryBagSkil(); //讓bag的圖消失
    }
}
