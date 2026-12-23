using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
public class senseiTrade_All : MonoBehaviour
{
    public static senseiTrade_All instance;
    public inventoryBag senseiTrade_itemData;


    [Header("內容物生成處")]
    public GameObject content_Pos;
    [Header("物品")]
    public GameObject InventoryContent;

    [Header("小攤販的標示價格的地方")]
    public GameObject itemMoneyPos_Obj;
    // itemModel itemModel; //當有格子添加時，添加空的資料


    private void Awake()
    {
        instance = this;
    }
    void Start()
    {
        // startGame();
    }
    public void startGame()
    {
        controllInventoryBox();
    }
    // Update is called once per frame
    void Update()
    {
        // if (Input.GetKeyDown(KeyCode.L))
        // {
        //     refreshTradeItem();
        // }
    }
    public void controllInventoryBox()
    {
        // 控制格子名稱(分類)
        // 0.能直接操控場上物件，就操控場上物件。不夠物件，再生成
        // 1.先把場上所有格子關閉
        // 2.確認 內容物生成處，子物件的數量，與 物品資訊比較
        var boxCount = content_Pos.transform.childCount; //場上盒子數量  
        if (boxCount >= senseiTrade_itemData.itemList.Count)
        {
            DomInventoryContentBox(boxCount);
        }
        else
        {
            // DOM
            DomInventoryContentBox(boxCount);
            // 生成
            InstantiateInventoryContentBox(boxCount);
        }
    }


    public void refreshTradeItem()
    {
        // 現有裝備砍掉
        senseiTrade_itemData.itemList.Clear();

        int itemCount = Random.Range(1, GameManager.instance.MapLV + 1);// 決定物品數量

        itemModel newItem = new itemModel();
        int newItemType = new();
        for (int i = 0; i < itemCount; i++)
        {
            newItem = new itemModel();
            newItemType = new();

            newItemType = designItemStatusVal.instance.designItemType();   //決定物品種類
            newItem = designItemStatusVal.instance.designIMG(newItem, newItemType); //決定物品圖案..物品顏色
            newItem.itemLV = GameManager.instance.MapLV; //決定物品等級
            // 
            newItem.itemAbility = new List<playerStatusDetail>();
            // 
            var tmpItemAbliity = designItemStatusVal.instance.materializationEquip(newItemType, GameManager.instance.MapLV).itemAbility;//生成隨機素質
            // newItem.itemAbility = tmpItemAbliity; //直接用會有問題  =>>>這裡要用深層複製
            for (int h = 0; h < tmpItemAbliity.Count; h++)
            {
                newItem.itemAbility.Add(tmpItemAbliity[h]);
            }

            senseiTrade_itemData.itemList.Add(newItem);
        }
        controllInventoryBox();
        // 售價 ,inventoryDrag
    }

    // 
    void InstantiateInventoryContentBox(int boxCount)
    {
        for (int i = 0; i < senseiTrade_itemData.itemList.Count - boxCount; i++)
        {
            int tNum = boxCount + i;
            // 
            GameObject tmpObj = Instantiate(InventoryContent);
            // sensei用
            tmpObj.GetComponentInChildren<inventoryDrag>().isSensei_Item = true;
            tmpObj.transform.Find("Image").tag = "sensei_Trader";
            // 
            tmpObj.transform.SetParent(content_Pos.transform);
            tmpObj.transform.localScale = new Vector3(1, 1, 1);
            tmpObj.name = senseiTrade_itemData.itemList[tNum].itemType.ToString();

            tmpObj.GetComponentInChildren<inventoryDrag>(true).itemDataNum =
                senseiTrade_itemData.itemList[tNum];

            if (tmpObj.name == "empty")
            {
                tmpObj.SetActive(false);
            }
            else
            {
                tmpObj.transform.Find("Image").GetComponent<Image>().sprite =
                    senseiTrade_itemData.itemList[tNum].itemSprite;
                tmpObj.transform.Find("Image").GetComponent<Image>().color =
                    senseiTrade_itemData.itemList[tNum].color;

                if (tmpObj.name == GameController.instance.bagPage)
                {
                    tmpObj.gameObject.SetActive(true);
                }
                else if (GameController.instance.bagPage == "all")
                {
                    tmpObj.gameObject.SetActive(true);
                }
                //0725
                else
                {
                    tmpObj.gameObject.SetActive(false);
                }
            }
        }
    }



    void DomInventoryContentBox(int boxCount)
    {
        // 場上已經有物件用，改名字
        for (int i = 0; i < boxCount; i++)
        {
            //預設物件全部關閉
            content_Pos.transform.GetChild(i).gameObject.SetActive(false);
        }
        //  boxCount 場上格子數>背包擁有物品數
        //  boxCount 場上格子數==背包擁有物品數
        //  boxCount 場上格子數<背包擁有物品數
        for (int i = 0; i < boxCount; i++)
        {
            //改名稱成裝備種類，切換分頁用
            if (i > senseiTrade_itemData.itemList.Count - 1)
            {
                return;
            }
            content_Pos.transform.GetChild(i).name = senseiTrade_itemData.itemList[
                i
            ].itemType.ToString();
            // 把代表的item塞入
            content_Pos.transform
                .GetChild(i)
                .Find("Image")
                .GetComponent<inventoryDrag>().itemDataNum = senseiTrade_itemData.itemList[i];


            var tmpObj = content_Pos.transform.GetChild(i);
            // 把滿足條件的改圖，放出來
            if (tmpObj.name == "empty")
            {
                tmpObj.gameObject.SetActive(false);
            }
            else
            {
                tmpObj.Find("Image").GetComponent<Image>().sprite =
                  senseiTrade_itemData.itemList[i].itemSprite;
                tmpObj.Find("Image").GetComponent<Image>().color =
                    senseiTrade_itemData.itemList[i].color;
                if (tmpObj.name == GameController.instance.bagPage)
                {
                    tmpObj.gameObject.SetActive(true);
                }
                else if (GameController.instance.bagPage == "all")
                {
                    tmpObj.gameObject.SetActive(true);
                }
                // 0725
                else
                {
                    tmpObj.gameObject.SetActive(false);
                }

            }
        }
    }


}
