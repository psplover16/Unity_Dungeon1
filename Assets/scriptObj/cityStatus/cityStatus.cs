using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "cityStatus", menuName = "Status Value/CityStatus")]
public class cityStatus : ScriptableObject
{
    public List<roleStatus> roleStatuses;
}

[System.Serializable]
public class roleStatus
{
    public string roleName;
    public bool getStatus;
    public int whichTextIndex;
    public int TextIndex;
}

public enum conversationRole
{
    player, sensei,vendor,blacksmith
}
