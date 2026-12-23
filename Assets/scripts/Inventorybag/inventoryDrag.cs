using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using System;
using TMPro;
public class inventoryDrag : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler, IPointerClickHandler, IPointerEnterHandler
{
    public int skillDataNum;
    public Transform originalParent;
    public Vector2 originalPos;
    public Transform startDragPos;

    // public int skillPageIndex;
    public itemModel itemDataNum; //代表哪個物件

    [Header("全部物品資料")]
    public inventoryBag inventoryBagData;
    [Header("儲物箱資料")]
    public inventoryBag treasureBoxData;

    [Header("身上物品資料")]
    public bodyEquipBag bodyEquipBagData;

    [Header("小攤販要出售的全部物品(資料)")]
    public inventoryBag senseiTrade_Data;
    // 
    // 

    [Header("是否是treasureBox的物品，影響拖曳後續")]
    public bool isTreasureBox_Item;
    [Header("是否是sensei出售的物品，影響拖曳後續")]
    public bool isSensei_Item;
    // 
    // 
    [Header("個人資料，要提取money用")]
    public statusValue playerBasic_Status;
    [Header("物品價格")]
    public int item_Price;
    [Header("攤販售價 變數")]
    public float senseiPriceVariable;
    [Header("雙擊時間")]
    public float minTime;
    float timeNow;
    GameObject delNotice;
    // 
    // 
    private void Start()
    {
        startDragPos = GameObject.Find("InvertoryMenu").transform;
        delNotice = GameObject.Find("Canvas/InvertoryMenu/noticeDeleteEquip");
        senseiPriceVariable = 1.5f;
    }
    private void OnEnable()
    {
        
    }
    private void Update()
    {
        if (timeNow > 0)
        {
            timeNow -= Time.deltaTime;
        }
    }

    // 計算物品價格
    void calcPrice()
    {
        // itemDataNum
        // isTreasureBox_Item
        // isSensei_Item
        // 計算詞綴數量
        int affixCount = 0;
        for (int i = 0; i < itemDataNum.itemAbility.Count; i++)
        {
            if (itemDataNum.itemAbility[i].val != 0)
            {
                affixCount++;
            }
        }

        item_Price = 0;
        // 小攤販售價
        if (isSensei_Item)
        {
            item_Price = (int)Math.Floor(senseiPriceVariable * Mathf.Pow(10, affixCount - 1) * (1 + itemDataNum.itemLV / 5));
        }
        //  背包物品售價
        if (!isTreasureBox_Item && !isSensei_Item)
        {
            item_Price = (int)Math.Floor(Mathf.Pow(10, affixCount - 1) * (1 + itemDataNum.itemLV / 10));
        }

    }

    // 
    public void OnPointerEnter(PointerEventData e)
    {
        calcPrice();
        senseiTrade_All.instance.itemMoneyPos_Obj.GetComponent<TMP_Text>().text = item_Price.ToString();
    }
    // 
    public void OnBeginDrag(PointerEventData eventData)
    {
        originalParent = transform.parent;
        originalPos = transform.position;
        // skillPageIndex = transform.GetSiblingIndex();
        // GetComponentInParent<GridLayoutGroup>().enabled = false;
        GetComponent<Image>().raycastTarget = false;
        transform.SetParent(startDragPos);
    }

    public void OnDrag(PointerEventData eventData)
    {
        // treasureBox_itemPos
        // inventoryBag_itemPos
        // if(eventData.pointerCurrentRaycast.gameObject.CompareTag("treasureBox_itemPos")){
        //     Debug.Log("Z1");
        // }else if(eventData.pointerCurrentRaycast.gameObject.CompareTag("inventoryBag_itemPos")){
        //   Debug.Log("Z2");
        // }
        // Debug.Log(eventData.pointerCurrentRaycast.gameObject.transform.parent.name);
        // Debug.Log(eventData.pointerCurrentRaycast.gameObject.transform.parent.parent.parent.parent.parent.name);
        transform.position = eventData.position;
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        // // 放為背包位置
        // // 回歸原位(父層位置)
        transform.SetParent(originalParent);
        transform.position = originalPos;
        GetComponent<Image>().raycastTarget = true;

        dragEnd(eventData);

        // else { }

        // playerStatus_Skill.instance.hotKeyDataToPic_skill(); //讓skill狀態有圖
        // inventoryBag_Skill.instance.turnOnOff_InventoryBagSkil(); //讓bag的圖消失
    }

    void dragEnd(PointerEventData eventData)
    {
        var e = eventData.pointerCurrentRaycast.gameObject;
        Debug.Log(e.gameObject.tag);
        // Debug.Log(e.transform.parent.name);
        if (e.CompareTag("playEquipBox"))
        {
            if (
                e.transform.parent.name
                == transform.parent.name
            )
            {
                // yield return null;
                // 丟到身上裝備位置
                // DOM的方式
                transform.parent.gameObject.SetActive(false);

                var i = e.transform.parent.name;
                bodyEquipBag.bodyType bodyEquipBagType = (bodyEquipBag.bodyType)Enum.Parse(
                    typeof(bodyEquipBag.bodyType),
                    i
                );

                itemModel tmpitem = new itemModel();
                tmpitem = bodyEquipBagData.bodyitemList[(int)bodyEquipBagType]; //身上裝備
                //

                if (tmpitem.itemType == equipList.types.empty)
                {
                    // 身上裝備若為空，身上裝備"變成"背包裝備，背包裝備刪除
                    bodyEquipBagData.bodyitemList[(int)bodyEquipBagType] = itemDataNum;
                    inventoryBagData.itemList.Remove(itemDataNum);
                }
                else
                {
                    // 身上裝備不為空，身上裝備"變成"背包裝備，背包裝備變成身上裝備
                    bodyEquipBagData.bodyitemList[(int)bodyEquipBagType] = itemDataNum;
                    int tt = inventoryBagData.itemList.IndexOf(itemDataNum);
                    inventoryBagData.itemList[tt] = tmpitem;
                }


                inventoryBag_All.instance.controllInventoryBox();
                playerStatus_Equip.instance.refreshEquip();
                playerStatusTotalVal_Calc.instance.refresh_Equip_PlayerStatusVal();
            }
        }
        else if (e.CompareTag("inventoryBag_itemPos"))
        {
            // 藏寶箱丟入背包
            if (isTreasureBox_Item)
            {
                // 儲物箱塞入背包 或 與背包物品交換
                if (e.name == "Viewport")
                {
                    // 塞入
                    // 判斷背包有沒有足夠的空格
                    if (inventoryBagData.itemList.Count < inventoryBagData.boxNum)
                    {
                        treasureBoxData.itemList.Remove(itemDataNum);
                        inventoryBagData.itemList.Add(itemDataNum);
                    }
                }
                else
                {
                    // 交換
                    itemModel bagItem = e.GetComponent<inventoryDrag>().itemDataNum;//要交換的 背包的物品
                    int bagItemNum = inventoryBagData.itemList.IndexOf(bagItem); //返回 要交換 背包物品在 inventoryBagData的索引值
                    // 
                    int boxItemNum = treasureBoxData.itemList.IndexOf(itemDataNum);//返回 儲物箱 treasureBoxData的索引值
                    // 
                    inventoryBagData.itemList[bagItemNum] = itemDataNum; //背包物品 等於 儲物箱物品
                    treasureBoxData.itemList[boxItemNum] = bagItem;//儲物箱物品 等於 背包物品
                }
                inventoryBag_All.instance.controllInventoryBox();
                treasureBox_All.instance.controllInventoryBox();
            }
            // 攤販物品塞入背包
            if (isSensei_Item)
            {
                // 塞入
                // 判斷背包有沒有足夠的空格
                if (inventoryBagData.itemList.Count < inventoryBagData.boxNum)
                {
                    if (playerBasic_Status.money >= item_Price)
                    {
                        playerBasic_Status.money -= item_Price;
                        senseiTrade_Data.itemList.Remove(itemDataNum);
                        inventoryBagData.itemList.Add(itemDataNum);
                        // 0725
                        inventoryBag_All.instance.controllInventoryBox();
                        senseiTrade_All.instance.controllInventoryBox();
                        GameManager.instance.refreshMoney();
                    }

                }

            }
        }
        else if (e.CompareTag("treasureBox_itemPos"))
        {
            // 背包物品塞入儲物箱 或 與 與 儲物箱物品交換
            if (!isTreasureBox_Item)
            {
                if (e.name == "Viewport")
                {
                    // 塞入
                    // 判斷 儲物箱 有沒有足夠的空格
                    if (treasureBoxData.itemList.Count < treasureBoxData.boxNum)
                    {
                        inventoryBagData.itemList.Remove(itemDataNum);
                        treasureBoxData.itemList.Add(itemDataNum);
                    }
                }
                else
                {
                    // 交換
                    itemModel boxItem = e.GetComponent<inventoryDrag>().itemDataNum;//要交換的 儲物箱的物品
                    int boxItemNum = treasureBoxData.itemList.IndexOf(boxItem); //返回 要交換 儲物箱 物品在 treasureBoxData 的索引值
                    // 
                    int bagItemNum = inventoryBagData.itemList.IndexOf(itemDataNum);//返回 背包物品在  inventoryBagData 的索引值
                    // 
                    inventoryBagData.itemList[bagItemNum] = boxItem; //背包物品 等於 儲物箱物品
                    treasureBoxData.itemList[boxItemNum] = itemDataNum;//儲物箱物品 等於 背包物品
                }
                inventoryBag_All.instance.controllInventoryBox();
                treasureBox_All.instance.controllInventoryBox();
            }
        }
        else if (e.CompareTag("sensei_Trader"))
        {
            if (isSensei_Item)
            {
                return;
            }
            playerBasic_Status.money += item_Price;
            senseiTrade_Data.itemList.Add(itemDataNum);
            inventoryBagData.itemList.Remove(itemDataNum);
            // 0725
            senseiTrade_All.instance.controllInventoryBox();
            inventoryBag_All.instance.controllInventoryBox();
            GameManager.instance.refreshMoney();
        }
    }
    public void OnPointerClick(PointerEventData eventData)
    {
        // Debug.Log(eventData);
        if (timeNow > 0)
        {
            // 技能教學模式下不行
            if (setting.instance.skillTrade.activeSelf)
            {
                return;
            }
            // 買賣不行
            if (setting.instance.senseiTrade.activeSelf)
            {
                return;
            }
            if (GameController.instance.isFastDelMode)
            {
                if (isTreasureBox_Item)
                {
                    treasureBoxData.itemList.Remove(itemDataNum);
                    treasureBox_All.instance.controllInventoryBox();
                }
                else
                {
                    inventoryBagData.itemList.Remove(itemDataNum);
                    inventoryBag_All.instance.controllInventoryBox();
                }

            }
            else
            {
                GameController.instance.itemDataNum = itemDataNum;
                GameController.instance.isTreasureBox_Item = isTreasureBox_Item;
                delNotice.SetActive(true);
            }
        }
        timeNow = minTime;

        // playerStatus_Equip.instance.refreshEquip();
        // playerStatusTotalVal_Calc.instance.refresh_Equip_PlayerStatusVal();
    }


}
