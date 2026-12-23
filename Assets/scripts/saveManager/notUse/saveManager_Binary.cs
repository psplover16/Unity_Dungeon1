using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.IO; //Input Output
using System.Runtime.Serialization.Formatters.Binary; //序列化>格式>二進制
public class saveManager_Binary : MonoBehaviour
{
    // Binary儲存的用法，但scriptObject不能直接儲存Binary格式
    public skillGetStatus skillGetStatus;

    public void saveGame()
    {


        if (!Directory.Exists(Application.dataPath + "/duengonSave")) // io 目錄是否存在該資料夾?? 創建目錄 。C#本身語言
        {
            Directory.CreateDirectory(Application.dataPath + "/duengonSave");
        }
        // 創建文件
        BinaryFormatter formatter = new BinaryFormatter(); //開啟二進制轉化

        FileStream file = File.Open(Application.dataPath + "/duengonSave/skillGet.txt", FileMode.Create); //開啟 FileStream
        formatter.Serialize(file, skillGetStatus); // 二進制寫入文件

        file.Close();
    }

    public void loadGame()
    {
        BinaryFormatter formatter = new BinaryFormatter(); //開啟二進制轉化
        if (File.Exists(Application.dataPath + "/duengonSave/skillGet.txt"))
        {


            FileStream file = new FileStream(
                Application.dataPath + "/duengonSave/skillGet.txt",
                FileMode.Open
            );


            skillGetStatus = (skillGetStatus)formatter.Deserialize(file); // 二進制寫入文件

            file.Close();
            playerStatus_Skill.instance.hotKeyDataToPic_skill(); //讓skill狀態有圖
            inventoryBag_Skill.instance.turnOnOff_InventoryBagSkil(); //讓bag的圖消失
        }
    }
}
