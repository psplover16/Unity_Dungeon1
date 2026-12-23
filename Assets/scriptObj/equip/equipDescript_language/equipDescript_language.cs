using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "new EquipList_Lang", menuName = "Status Value/new EquipList_Lang")]
public class equipDescript_language : ScriptableObject
{
    public List<keyValue_String> data;
}
[System.Serializable]
public class keyValue_String
{
    public string KeyName;
    public string Lang;

}