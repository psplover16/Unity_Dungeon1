using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class saveManager_playerprefs : MonoBehaviour
{
    // public skillGetStatus skillGetStatus;

    // public void saveData()
    // {
    //     // object 是最基底
    //     var json = JsonUtility.ToJson(skillGetStatus);
    //     PlayerPrefs.SetString("skillData", json);
    //     PlayerPrefs.Save();
    // }

    // public void loadData()
    // {
    //     if (PlayerPrefs.HasKey("skillData"))
    //     {
    //         JsonUtility.FromJsonOverwrite(PlayerPrefs.GetString("skillData"), skillGetStatus);
    //         playerStatus_Skill.instance.hotKeyDataToPic_skill(); //讓skill狀態有圖
    //         inventoryBag_Skill.instance.turnOnOff_InventoryBagSkil(); //讓bag的圖消失
    //     }
    // }

    // [UnityEditor.MenuItem("developer/delete PlayerPrefsAll")] //使menu介面上出現可以使用該函示的選項，但該函式必須是static
    // public static void delete()
    // {
    //     PlayerPrefs.DeleteAll();
    //     // PlayerPrefs.DeleteKey("skillData");
    // }
}
