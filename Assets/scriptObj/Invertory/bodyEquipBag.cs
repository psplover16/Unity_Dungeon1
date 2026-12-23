using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "bodyEquipBag", menuName = "bodyEquipBag")]
public class bodyEquipBag : ScriptableObject
{
    // public status
    public enum bodyType
    {
        head, body, weapon, shoes
    }
    public List<itemModel> bodyitemList = new List<itemModel>();
}
