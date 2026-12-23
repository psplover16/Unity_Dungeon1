using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.IO; //Input Output
// xml
using System.Xml.Serialization;
public class SaveManager_XML : MonoBehaviour
{
    public skillGetStatus skillGetStatus;

    public void saveGame()
    {


        if (!Directory.Exists(Application.dataPath + "/duengonSave")) // io 目錄是否存在該資料夾?? 創建目錄 。C#本身語言
        {
            Directory.CreateDirectory(Application.dataPath + "/duengonSave");
        }
        // 創建文件
        XmlSerializer xml = new XmlSerializer(skillGetStatus.GetType()); //開啟二進制轉化

        FileStream file = File.Open(Application.dataPath + "/duengonSave/skillGet.xml", FileMode.Create); //開啟 FileStream

        xml.Serialize(file, skillGetStatus);
        // 
        file.Close();
    }

    public void loadGame()
    {
        XmlSerializer xml = new XmlSerializer(skillGetStatus.GetType()); //開啟二進制轉化
        if (File.Exists(Application.dataPath + "/duengonSave/skillGet.xml"))
        {

            FileStream file = new FileStream(
                Application.dataPath + "/duengonSave/skillGet.xml",
                FileMode.Open
            );
            // 單純資料用
            skillGetStatus = (skillGetStatus)xml.Deserialize(file);



            file.Close();
            playerStatus_Skill.instance.hotKeyDataToPic_skill(); //讓skill狀態有圖
            inventoryBag_Skill.instance.turnOnOff_InventoryBagSkil(); //讓bag的圖消失
        }
    }


}
