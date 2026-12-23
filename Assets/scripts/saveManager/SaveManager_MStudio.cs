using System.Collections;
using System.Collections.Generic;
using UnityEngine;
//json
using System.IO; //Input Output
using System.Runtime.Serialization.Formatters.Binary; //序列化>格式>二進制

//

// 儲存在unity指定的位置，序列化成json
public class SaveManager_MStudio : MonoBehaviour
{
    public static SaveManager_MStudio instance;
    [Header("城市人物對話狀況 及 人物是否出現")]
    public cityStatus cityStatus_data;
    [Header("城市中攤販販售的物品資料")]
    public inventoryBag tradeInventory_data;
    [Header("人物背包物品資料")]
    public inventoryBag inventoryBag_data;
    [Header("人物身上裝備資料")]
    public bodyEquipBag bodyEquip_data;
    [Header("人物儲物箱資料")]
    public inventoryBag treasurexBox_data;
    [Header("人物基本素質/上一次爬樓/最高爬樓紀錄/金錢")]
    public statusValue playerBasicVal_data;
    [Header("技能得到狀況")]
    public skillGetStatus skillGetStatus_data;



    private void Awake()
    {
        instance = this;
    }
    public void saveGame()
    {
        saveManager.saveData_JsonToExport(cityStatus_data, true, false, "duengonSave", "cityStatus");
        saveManager.saveData_JsonToExport(tradeInventory_data, true, false, "duengonSave", "tradeInventory");
        saveManager.saveData_JsonToExport(inventoryBag_data, true, false, "duengonSave", "inventoryBag");
        saveManager.saveData_JsonToExport(bodyEquip_data, true, false, "duengonSave", "bodyEquip");
        saveManager.saveData_JsonToExport(treasurexBox_data, true, false, "duengonSave", "treasurexBox");
        saveManager.saveData_JsonToExport(playerBasicVal_data, true, false, "duengonSave", "playerBasicVal");
        saveManager.saveData_JsonToExport(skillGetStatus_data, true, false, "duengonSave", "skillGetStatus");

    }

    public void loadGame()
    {

        StartCoroutine(_load());
    }


    IEnumerator _load()
    {
        saveManager.loadData_Json_OverWrite(cityStatus_data, false, "duengonSave", "cityStatus");
        saveManager.loadData_Json_OverWrite(tradeInventory_data, false, "duengonSave", "tradeInventory");
        saveManager.loadData_Json_OverWrite(inventoryBag_data, false, "duengonSave", "inventoryBag");
        saveManager.loadData_Json_OverWrite(bodyEquip_data, false, "duengonSave", "bodyEquip");
        saveManager.loadData_Json_OverWrite(treasurexBox_data, false, "duengonSave", "treasurexBox");
        saveManager.loadData_Json_OverWrite(playerBasicVal_data, false, "duengonSave", "playerBasicVal");
        saveManager.loadData_Json_OverWrite(skillGetStatus_data, false, "duengonSave", "skillGetStatus");
        yield return null;
        refreshStartGame();
    }



    void refreshStartGame()
    {
        GameManager.instance.startGame();
        inventoryBag_All.instance.startGame();
        inventoryBag_Skill.instance.startGame();
        playerStatus_Equip.instance.startGame();
        treasureBox_All.instance.startGame();
        charpcterTalk.instance.startGame();
        senseiTrade_All.instance.startGame();
    }

    private void refreshInventoryBag_skill()
    {
        playerStatus_Skill.instance.hotKeyDataToPic_skill(); //讓skill狀態有圖
        inventoryBag_Skill.instance.turnOnOff_InventoryBagSkil(); //讓bag的圖消失
    }

    // 刷新身上裝備
    private void refreshInventoryBag_item()
    {
        inventoryBag_All.instance.controllInventoryBox();
    }


    // 刷新背包裝備
    private void refreshBody_item()
    {
        playerStatus_Equip.instance.refreshEquip();
    }
}
