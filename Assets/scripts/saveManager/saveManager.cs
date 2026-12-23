using System.Collections;
using System.Collections.Generic;
using UnityEngine;
//
using System;//用於引用action<int,int> Func<T1, t-return>
using System.IO;
using System.Runtime.Serialization.Formatters.Binary;

public class saveManager
{
    #region  Json
    public static void saveData_JsonToExport(
        object obj,
        bool readStatus, //可閱讀性
        bool binaryStatus, //是否用binary加密
        string PathName,
        string dataName
    )
    {
        var directoryPath = Path.Combine(Application.dataPath, PathName);
        // 先創建資料夾
        if (!Directory.Exists(directoryPath))
        {
            // Application.dataPath
            // Application.persistentDataPath
            //   Directory.CreateDirectory(pathName); //存在根目錄
            Directory.CreateDirectory(directoryPath);
        }
        var path = Path.Combine(Application.dataPath + "/" + PathName, dataName);
        var json = JsonUtility.ToJson(obj, readStatus); //轉成json
        if (binaryStatus)
        {
            BinaryFormatter formator = new BinaryFormatter(); //開啟二進制轉化
            FileStream file = File.Open(path, FileMode.Create); //開啟 FileStream
            // FileStream file = File.Create(Application.dataPath + "/duengonSave/skillGet.txt"); //複寫或創造 FileStream

            // // Stream file = File.Open(
            // //     Application.dataPath + "/duengonSave/skillGet.txt",
            // //     FileMode.Open
            // // );


            formator.Serialize(file, json);
            file.Close();
            Debug.Log("儲存成功" + path);
        }
        else
        {
            try
            {
                File.WriteAllText(path, json);
#if UNITY_EDITOR
                Debug.Log("儲存成功" + path);
#endif
            }
            catch (System.Exception e)
            {
#if UNITY_EDITOR
                Debug.Log(e);
#endif
                throw;
            }
        }
    }

    //     public static T loadData_Json<T>(string PathName, string dataName)
    //     {
    //         var path = Path.Combine(Application.dataPath + "/" + PathName, dataName);
    //         try
    //         {
    //             if (File.Exists(path))
    //             {
    //                 var json = File.ReadAllText(path); //這個方法會開啟檔案、讀取檔案中的所有文字，並以字串的形式傳回它。 然後關閉檔案。
    //                 var data = JsonUtility.FromJson<T>(path);

    //                 return data;
    //             }
    //             else
    //             {
    // #if UNITY_EDITOR
    //                 Debug.Log("沒有找到存檔" + path);

    // #endif
    //                 return default;
    //             }
    //         }
    //         catch (System.Exception e)
    //         {
    // #if UNITY_EDITOR
    //             Debug.Log(e);
    //             return default;
    // #endif
    //         }
    //     }

    // 對於繼承自 ScriptableObject及MonoBehaviour,不能用FromJson。FromJson用於純數據 比如skillDetail
    public static void loadData_Json_OverWrite(
        object obj,
        bool BinaryStatus,
        string PathName,
        string dataName,
        Action act = null
    )
    {
        var path = Path.Combine(Application.dataPath + "/" + PathName, dataName);

        try
        {
            if (BinaryStatus)
            {
                BinaryFormatter bf = new BinaryFormatter();
                FileStream file = File.Open(path, FileMode.Open);
                var data = bf.Deserialize(file).ToString();
                JsonUtility.FromJsonOverwrite(data, obj);
                file.Close();
            }
            else
            {
                var json = File.ReadAllText(path); //這個方法會開啟檔案、讀取檔案中的所有文字，並以字串的形式傳回它。 然後關閉檔案。
                JsonUtility.FromJsonOverwrite(json, obj);
            }
            if (act != null)
            {
                act();
            }

#if UNITY_EDITOR
            Debug.Log("讀取成功" + path);
#endif
        }
        catch (System.Exception e)
        {
#if UNITY_EDITOR
            Debug.Log("讀取錯誤" + e);
            saveData_JsonToExport(obj, true, true, PathName, dataName);
            // loadData_Json_OverWrite(obj, BinaryStatus, PathName, dataName, act = null);
#endif
        }
    }
    #endregion
}
