using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class designItemStatusVal : MonoBehaviour
{
    // 

    public static designItemStatusVal instance;

    [Header("生成詞綴時，放不是0的值")]
    public List<playerStatusDetail> notZeroData = new List<playerStatusDetail>();
    [Header("裝備詞墜數量機率(範圍)")] //設定 各詞綴數量的機率，各詞綴皆設定 最低及最高數值，再利用random(0,101)去抓落點處的機率
    public equipBasicVal[] affixProbability;
    public List<equipList> EquipList = new List<equipList>();

    public itemModel itemModel; //要生成的物品
    [Header("小數點後第幾位")]
    public int dotNum;
    [Header("地圖等級 與 物品素質關係")]
    public int itemMAPLV_condition;


    // 

    string playerAbilityKey;

    float playerAbilityVal;
    // public bool isLucky; //生成的裝備，是否屬於幸運 ，幸運的話，多少機率多出一詞綴
    [Header("若是幸運，多少機率多出一詞綴")]
    [Range(0, 1)]
    public float luckyNum;//多少機率多出一詞綴


    private void Awake()
    {
        instance = this;
    }
    private void Start()
    {
        // Debug.Log((int)bodyEquipBag.bodyType.head);
    }


    // 決定物品種類，EquipList是List，分別塞入 頭/身/武器/鞋，生成物品基礎參數。此處從List隨機挑一個
    public int designItemType()
    {
        int randomItem = Random.Range(0, EquipList.Count);
        return randomItem;
    }

    public itemModel designIMG(itemModel item, int itemType)
    {
        // 一.決定物品種類
        item.itemName = "";
        item.itemType = EquipList[itemType].itemType;
        // 二.決定物品圖片
        item.itemSprite = EquipList[itemType].image[
            Random.Range(0, EquipList[itemType].image.Count)
        ];
        // 三.決定物品顏色，顏色有限制，不能太黑
        float r, g, b;
        do
        {
            r = Random.Range(0, 1.0f);
            g = Random.Range(0, 1.0f);
            b = Random.Range(0, 1.0f);
        } while (r + g + b < 0.6f);
        item.color = new Color(r, g, b);
        return item;
    }

  
    public itemModel materializationEquip(int itemType, int mapLv,bool isLucky=false)
    {
        // 準備生成素質
        notZeroData.Clear();
        itemModel.itemAbility.Clear();
        // 四.每個值都跑一遍，每個值都隨機，生成基礎參數。並把 生成的素質非0的詞綴，放到notZeroData
        getAllAffix_and_zeroAffix(itemType, mapLv);

        // 五. 把上述生成非0詞綴列表，砍到詞綴指定數量 (calculateAffix=>>計算詞綴數量)
        zeroAffixList_TO_calculateAffix(isLucky);

        // 
        // 六. DOM itemModel 裡面數量

        foreach (var item in notZeroData)
        {
            for (int h = 0; h < itemModel.itemAbility.Count; h++)
            {
                if (itemModel.itemAbility[h].KeyName == item.KeyName)
                {
                    itemModel.itemAbility[h].val = item.val;
                }
            }
        }
        return itemModel;
    }



    private void getAllAffix_and_zeroAffix(int randomItem, int mapLv)
    {
        // 二. 每個值都跑一遍，每個值都隨機，生成基礎參數
        for (int i = 0; i < EquipList[randomItem].playerAbility.Count; i++)
        {
            // Debug.Log(equipList.abilityVector2Data.movespeed);
            var equipList_playerAbility = EquipList[randomItem].playerAbility[i];
            switch (i)
            {
                case (int)equipList.abilityVector2Data.attackDamage_float: //固定0~1
                    playerAbilityKey = equipList_playerAbility.KeyName;
                    playerAbilityVal =
                        Mathf.Round(
                            Random.Range(equipList_playerAbility.min, equipList_playerAbility.max)
                                * Mathf.Pow(10, dotNum)
                        ) / Mathf.Pow(10, dotNum); //攻擊傷害浮點數_ 最小值/最大值

                    break;
                default:
                    playerAbilityKey = equipList_playerAbility.KeyName;
                    playerAbilityVal =
                        Mathf.Round(
                            Random.Range(
                                equipList_playerAbility.min
                                    * (1 + mapLv / itemMAPLV_condition),
                                equipList_playerAbility.max
                                    * (1 + mapLv / itemMAPLV_condition)
                            ) * Mathf.Pow(10, dotNum)
                        ) / Mathf.Pow(10, dotNum);

                    break;
            }
            var playerStatusDetailT = new playerStatusDetail();
            // 把非0的存起
            var playerStatusDetail_notZero = new playerStatusDetail();

            if (playerAbilityVal != 0)
            {
                playerStatusDetail_notZero.KeyName = playerAbilityKey;
                playerStatusDetail_notZero.val = playerAbilityVal;
                notZeroData.Add(playerStatusDetail_notZero);
            }
            playerStatusDetailT.KeyName = playerAbilityKey;
            playerStatusDetailT.val = 0;
            // 從非0的List挑出 ??個詞綴    
            itemModel.itemAbility.Add(playerStatusDetailT);
        }
    }

    private void zeroAffixList_TO_calculateAffix(bool isLucky)
    {
        int addixNum = calculateAffix(isLucky);
#if UNITY_EDITOR
        // Debug.Log(addixNum); //
        // Debug.Log(notZeroData.Count);
#endif
        while (notZeroData.Count != addixNum)
        {
            notZeroData.Remove(notZeroData[Random.Range(0, notZeroData.Count)]);
        }
    }


    private int calculateAffix(bool isLucky)
    {
        //計算詞綴數量
        int thisItemAffixNum = 0; //此次物品幾詞??
        float itemP = Random.Range(0, 101); //此次物品機率骰值
        for (int i = 0; i < affixProbability.Length; i++)
        {
            if ((itemP >= affixProbability[i].min) && (itemP <= affixProbability[i].max))
            {
                thisItemAffixNum = int.Parse(affixProbability[i].KeyName);
                break;
            }
        }
        // 
        if (isLucky)
        {
            if (luckyNum >= Random.Range(0, 1f))
            {
                thisItemAffixNum += 1;
            }
        }
        return thisItemAffixNum;
    }








}
