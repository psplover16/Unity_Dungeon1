using System.Collections;
using System.Collections.Generic;
using UnityEngine;
//json
using System.IO; //Input Output
using System.Runtime.Serialization.Formatters.Binary; //序列化>格式>二進制
public class saveManager_Json : MonoBehaviour
{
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


        // skilldata轉二進制，存到file,但scriptobject不能直接二進制儲存，需轉換成JSON
        var json = JsonUtility.ToJson(skillGetStatus); //轉成json

        // 1.單純寫入-用於單純字串/數字，此處不適合
        StreamWriter sw = new StreamWriter(file);
        sw.Write(json);


        // 
        sw.Flush(); //清除目前寫入器 (Writer) 的所有緩衝區，並且造成所有緩衝資料都寫入基礎資料流。
        sw.Close();//關閉目前的 StreamWriter 物件和基礎資料流。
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
            StreamReader sr = new StreamReader(file);

            JsonUtility.FromJsonOverwrite(sr.ReadLine(), skillGetStatus);


            sr.Close();
            file.Close();
            playerStatus_Skill.instance.hotKeyDataToPic_skill(); //讓skill狀態有圖
            inventoryBag_Skill.instance.turnOnOff_InventoryBagSkil(); //讓bag的圖消失
        }
    }
}
