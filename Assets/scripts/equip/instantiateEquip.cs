using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class instantiateEquip : MonoBehaviour
{
    public List<equipList> EquipList = new List<equipList>();
    public inventoryBag bag;


    public bool isLucky; //生成的裝備，是否屬於幸運 ，幸運的話，多少機率多出一詞綴
    [Header("若是幸運，多少機率多出一詞綴")]
    [Range(0, 1)]
    public float luckyNum;//多少機率多出一詞綴

    // 
    float r, g, b;
    string playerAbilityKey;
    float playerAbilityVal;

    // 
    public void getItem()
    {
        // 先判斷格子是否為空,背包格子數量大於背包物品數量
        // 格子空的時候
        // 1.檢查格子內部的資料,在空的部分 塞進去新資料
        // 2.若無空格，則不撿
        if (bag.boxNum > bag.itemList.Count)
        {
            itemModel newItem = new itemModel();
            int newItemType = new();
            // 
            newItemType = designItemStatusVal.instance.designItemType();   //決定物品種類
            newItem = designItemStatusVal.instance.designIMG(newItem, newItemType); //決定物品圖案..物品顏色
            newItem.itemLV = GameManager.instance.MapLV; //決定物品等級
            //  
            newItem.itemAbility = new List<playerStatusDetail>();
            //    
            var tmpItemAbliity = designItemStatusVal.instance.materializationEquip(newItemType, GameManager.instance.MapLV, isLucky).itemAbility;//生成隨機素質
            // newItem.itemAbility = tmpItemAbliity; //直接用會有問題  =>>>這裡要用深層複製
            for (int h = 0; h < tmpItemAbliity.Count; h++)
            {
                newItem.itemAbility.Add(tmpItemAbliity[h]);
            }
            // 塞進背包
            bag.itemList.Add(newItem);
            // 刷新背包
            inventoryBag_All.instance.controllInventoryBox();

            Destroy(gameObject);
        }
        else
        {
            GetComponent<Animator>().SetTrigger("open");
        }
    }
}
