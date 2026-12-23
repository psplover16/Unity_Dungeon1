using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "bag", menuName = "bag")]
public class inventoryBag : ScriptableObject
{
    public int boxNum;
    public List<itemModel> itemList = new List<itemModel>();

}
