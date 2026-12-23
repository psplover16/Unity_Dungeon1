using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
public class treasureBox_All : MonoBehaviour
{
    public static treasureBox_All instance;

    [Header("儲物箱擁有的物品")]
    public inventoryBag treasureBoxData;
    [Header("空格子生成處")]
    public GameObject emptyBox_Pos;
    [Header("空格子")]
    public GameObject emptyBox;
    [Header("內容物生成處")]
    public GameObject content_Pos;
    [Header("物品")]
    public GameObject InventoryContent;
    itemModel itemModel; //當有格子添加時，添加空的資料



    private void Awake()
    {
        instance = this;
    }
    private void Start()
    {
        // startGame();
    }
    public void startGame()
    {
        refreshEmptyBox();
        controllInventoryBox();
    }
    private void Update()
    {
        // if (Input.GetKeyDown(KeyCode.Z))
        // {
        //     addInventoryBox_Data();
        //     refreshEmptyBox();
        // }
    }

    public void controllInventoryBox()
    {
        // 控制格子名稱(分類)
        // 0.能直接操控場上物件，就操控場上物件。不夠物件，再生成
        // 1.先把場上所有格子關閉
        // 2.確認 內容物生成處，子物件的數量，與 物品資訊比較
        var boxCount = content_Pos.transform.childCount; //場上盒子數量  
        if (boxCount >= treasureBoxData.itemList.Count)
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

    void InstantiateInventoryContentBox(int boxCount)
    {
        for (int i = 0; i < treasureBoxData.itemList.Count - boxCount; i++)
        {
            int tNum = boxCount + i;
            GameObject tmpObj = Instantiate(InventoryContent);
            // 儲物箱用
            tmpObj.GetComponentInChildren<inventoryDrag>().isTreasureBox_Item = true;
            tmpObj.transform.Find("Image").tag = "treasureBox_itemPos";
            // 
            tmpObj.transform.SetParent(content_Pos.transform);
            tmpObj.transform.localScale = new Vector3(1, 1, 1);
            tmpObj.name = treasureBoxData.itemList[tNum].itemType.ToString();

            tmpObj.GetComponentInChildren<inventoryDrag>(true).itemDataNum =
                treasureBoxData.itemList[tNum];

            if (tmpObj.name == "empty")
            {
                tmpObj.SetActive(false);
            }
            else
            {
                tmpObj.GetComponentInChildren<Image>(true).sprite =
                    treasureBoxData.itemList[tNum].itemSprite;
                tmpObj.GetComponentInChildren<Image>(true).color =
                    treasureBoxData.itemList[tNum].color;

                if (tmpObj.name == GameController.instance.bagPage)
                {
                    tmpObj.gameObject.SetActive(true);
                }
                else if (GameController.instance.bagPage == "all")
                {
                    tmpObj.gameObject.SetActive(true);
                }
                else
                {
                    tmpObj.gameObject.SetActive(false);
                }
            }
        }
    }

    void DomEmptyBox()
    {
        // emptyBox 全部關掉
        for (int i = 0; i < emptyBox_Pos.transform.childCount; i++)
        {
            emptyBox_Pos.transform.GetChild(i).gameObject.SetActive(false);
        }
        int needOpenEmptyBox = 0;
        foreach (var item in treasureBoxData.itemList)
        {
            if (item.itemType.ToString() == GameController.instance.bagPage)
            {
                needOpenEmptyBox++;
            }
        }

        if (GameController.instance.bagPage == "all")
        {
            for (int i = 0; i < emptyBox_Pos.transform.childCount; i++)
            {
                emptyBox_Pos.transform.GetChild(i).gameObject.SetActive(true);
            }
        }
        else
        {
            for (int i = 0; i < needOpenEmptyBox; i++)
            {
                emptyBox_Pos.transform.GetChild(i).gameObject.SetActive(true);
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
            if (i > treasureBoxData.itemList.Count - 1)
            {
                return;
            }
            content_Pos.transform.GetChild(i).name = treasureBoxData.itemList[
                i
            ].itemType.ToString();
            // 把代表的item塞入
            content_Pos.transform
                .GetChild(i)
                .Find("Image")
                .GetComponent<inventoryDrag>().itemDataNum = treasureBoxData.itemList[i];

            DomEmptyBox();
            var tmpObj = content_Pos.transform.GetChild(i);
            // 把滿足條件的改圖，放出來
            if (tmpObj.name == "empty")
            {
                tmpObj.gameObject.SetActive(false);
            }
            else
            {
                tmpObj.Find("Image").GetComponent<Image>().sprite =
                  treasureBoxData.itemList[i].itemSprite;
                tmpObj.Find("Image").GetComponent<Image>().color =
                    treasureBoxData.itemList[i].color;
                if (tmpObj.name == GameController.instance.bagPage)
                {
                    tmpObj.gameObject.SetActive(true);
                }
                else if (GameController.instance.bagPage == "all")
                {
                    tmpObj.gameObject.SetActive(true);
                }
                else
                {
                    tmpObj.gameObject.SetActive(false);
                }

            }
        }
    }

    #region  空格子(BG)
    // 刷新空格子數(UI)
    public void refreshEmptyBox()
    {
        // 1.檢查格子數
        // 2.如果格子數不夠，就補上
        while (emptyBox_Pos.transform.childCount < treasureBoxData.boxNum)
        {
            addInventoryBox();
        }
    }

    // 修改資料，添加新空格子
    public void addInventoryBox_Data()
    {
        // treasureBoxData.itemList.Add(itemModel);
        treasureBoxData.boxNum++;
    }

    // 在場景上添加空格子
    void addInventoryBox()
    {
        GameObject t = Instantiate(emptyBox);
        t.name = "emptyBox_Inventory";
        t.transform.SetParent(emptyBox_Pos.transform);
        t.transform.localScale = new Vector3(1, 1, 1);
    }
    #endregion
}
