using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

// 1.音效
// 2.BASICUI BUTTON全部功能 (EX.登出....)
// 3.傳送門
// 4.
// 5.開啟時讀取存檔的功能
// 6.存檔功能
// 7.寶箱生成優化>>是否要破壞
public class GameController : MonoBehaviour
{
    public static GameController instance;
    // public int MapLV => GameManager.instance.MapLV; //目前樓層數
    [Header("背包頁面")]
    public string bagPage; //不能直接放在chooseBagPage裡，因為平時是關閉的 (在選擇頁面時，因為會刷新場景上的物品，所以要記錄選哪一頁，讓刷新出來的物品在經過選擇用)
    // 刪除背包物品用
    public itemModel itemDataNum; //代表哪個物件(刪除哪個物件?)

    [Header("是否是treasureBox的物品")]
    public bool isTreasureBox_Item;
    public GameObject delNotice; //刪除物品的提示

    // public statusValue basicStatusData;

    [Header("全部背包物品資料")]
    public inventoryBag inventoryBagData; //把刪除背包物品這樣功能，放在gamecontroller，當全域用
    [Header("儲物箱資料")]
    public inventoryBag treasureBoxData;

    [Header("更改環境光")]
    public byte r, g, b, a;
    // [Header("目前樓層數")]
    [Header("是否處於快速刪除模式")]
    public bool isFastDelMode;
    public GameObject HP_UI;
    public GameObject settingButton;
    public GameObject settingPage;
    public GameObject skill_UI;
    // 
    private void Awake()
    {
        instance = this;

    }

    void Start()
    {
        // toCityScene();
        // Debug.Log(1024<<2);//4096
        //                 數值   2進制時表示數字  處理過的數字
        // Debug.Log(8>>1);//4    1000           0100
        // Debug.Log(1<<0);//1    0001           0001
        // Debug.Log(1<<1);//2                   0010
        // Debug.Log(1<<2);//4
        // Debug.Log(1<<3);//8
        // Debug.Log(2<<0);//2    0010           0010
        // Debug.Log(2<<1);//4                   0100
        // Debug.Log(2<<2);//8
        // Debug.Log(1<<9);//512
    }

    // Update is called once per frame
    void Update()
    {
        // changeEnviroment(r, g, b, a);
        // change_MapLV_History();
        // Debug.Log(MapLV);
    }

    // 前往city要調整的事項
    public void toCityScene()
    {
        // 把HPUI 關掉
        HP_UI.SetActive(false);
        settingButton.SetActive(true);
        settingPage.SetActive(false);
        skill_UI.SetActive(false);

    }
    public void toDungeonScene()
    {
        HP_UI.SetActive(true);
        settingButton.SetActive(true);
        settingPage.SetActive(false);
        skill_UI.SetActive(true);
    }

    public void toTitleScene()
    {
        HP_UI.SetActive(false);
        settingButton.SetActive(false);
        settingPage.SetActive(false);
        skill_UI.SetActive(false);
    }



    // 刪除背包-裝備(YES)
    public void delInventoryEquip()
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

        delNotice.SetActive(false);
    }
    // 刪除背包--裝備(No)
    public void canceldelInventoryEquip()
    {
        delNotice.SetActive(false);
    }

    // 更改環境光
    void changeEnviroment(byte r, byte g, byte b, byte a)
    {
        // https://docs.unity3d.com/cn/2021.2/ScriptReference/RenderSettings.html
        RenderSettings.ambientLight = new Color32(r, g, b, a);
    }
    // 更改
}
