using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class itemModel
{
    // 儲存裝備的格式
    public string itemName;
    public equipList.types itemType;
    public Sprite itemSprite;
    public Color color;
    public int itemLV;

    public List<playerStatusDetail> itemAbility;

}
