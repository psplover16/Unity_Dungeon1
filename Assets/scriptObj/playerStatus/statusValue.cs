using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "new status", menuName = "Status Value/new StatusValue")]
public class statusValue : ScriptableObject
{
    [Header("上一次是爬幾樓")]
    public int MapLV_Last;
    [Header("歷史最高紀錄樓層數")]
    public int MapLV_History;
    [Header("金錢")]
    public int money;
    // 放在人物屬性列表，表示數性值
    // 放在總裝備列表，總屬性值
    public List<playerStatusDetail> status_Value;
}

[System.Serializable]
public class playerStatusDetail
{
    public string KeyName;
    public float val;
}
