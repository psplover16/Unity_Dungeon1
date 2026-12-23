using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;

public class playerStatusTotalVal_Calc : MonoBehaviour
{
    public static playerStatusTotalVal_Calc instance;

    [Header("玩家基礎屬性")]
    public statusValue playerBasicData;

    [Header("玩家身上裝備")]
    public bodyEquipBag bodyEquipData;

    [Header("放 素質實體化的地方")]
    public GameObject statusValueDescript;

    [Header("生成說明用的空物件")]
    public GameObject statusValueEmptyDescript;

    [Header("放裝備總數值")]
    public List<playerStatusDetail> totalEquipVal = new List<playerStatusDetail>();

    [Header("放裝備與身體素質加總")]
    public List<playerStatusDetail> totalEquip_PlayerStatus_Val = new List<playerStatusDetail>();
    [Header("放descript用的語言包")]
    public equipDescript_language inventoryDescriptLangData;
    playerController player_controll;
    private void Awake()
    {
        instance = this;
        foreach (var item in playerBasicData.status_Value)
        {
            var tmpObj = Instantiate(statusValueEmptyDescript);
            tmpObj.name = item.KeyName;
            tmpObj.SetActive(false);
            tmpObj.transform.SetParent(statusValueDescript.transform);
        }
        refresh_Equip_PlayerStatusVal();
    }

    void Start()
    {
        // player_controll = GameObject.Find("Player").GetComponent<playerController>();

        // player_controll.HP = player_controll.basicHP;
    }

    // playerStatusTotalVal_Calc.instance.refresh_Equip_PlayerStatusVal();
    public void refresh_Equip_PlayerStatusVal()
    {
        calcEquipDataVal(null); // 計算 全部裝備素質

        if (totalEquipVal.Count != playerBasicData.status_Value.Count)
        {
            // Debug.Log("Z1");
            calc_PlayerVal();
        }
        else
        {
            //  Debug.Log("Z2");
            // 計算 裝備+身體素質
            calc_PlayerVal_EquipDataVal();
        }
        totalPlayerVal_toDescript();
        // Debug.Log(SceneManager.GetActiveScene().name);
        if (SceneManager.GetActiveScene().name == "dungeon")
        {
            totalEquip_PlayerStatusVal_toPlayerController();
        }


    }
    void calcEquipDataVal(Action act)
    {

        for (int h = 0; h < totalEquipVal.Count; h++)
        {
            totalEquipVal[h].val = 0;
        }

        // 計算 全部裝備素質
        for (int i = 0; i < bodyEquipData.bodyitemList.Count; i++)
        {
            // totalEquipVal
            // 種類不為空才列入計算數值
            if (bodyEquipData.bodyitemList[i].itemType != equipList.types.empty)
            {
                // 總裝備最一開始用ADD的方式加入
                if (totalEquipVal.Count != bodyEquipData.bodyitemList[i].itemAbility.Count)
                {
                    for (int j = 0; j < bodyEquipData.bodyitemList[i].itemAbility.Count; j++)
                    {
                        var tmp = new playerStatusDetail();
                        tmp.KeyName = bodyEquipData.bodyitemList[i].itemAbility[j].KeyName;
                        tmp.val = bodyEquipData.bodyitemList[i].itemAbility[j].val;
                        totalEquipVal.Add(tmp);
                    }
                }
                else
                {
                    for (int j = 0; j < bodyEquipData.bodyitemList[i].itemAbility.Count; j++)
                    {
#if UNITY_EDITOR
                        if (
                            totalEquipVal[j].KeyName
                            != bodyEquipData.bodyitemList[i].itemAbility[j].KeyName
                        )
                        {
                            Debug.Log(totalEquipVal[j].KeyName);
                            Debug.Log(bodyEquipData.bodyitemList[i].itemAbility[j].KeyName);
                            Debug.Log(j);
                        }
#endif

                        totalEquipVal[j].KeyName =
                            bodyEquipData.bodyitemList[i].itemAbility[j].KeyName;
                        totalEquipVal[j].val += bodyEquipData.bodyitemList[i].itemAbility[j].val;
                        // totalEquipVal.Add(tmp);
                    }
                }
            }

            if (act != null)
            {
                act();
            }
        }
    }



    // 計算總身體素質
    void calc_PlayerVal()
    {
        for (int i = 0; i < playerBasicData.status_Value.Count; i++)
        {
            if (totalEquip_PlayerStatus_Val.Count != playerBasicData.status_Value.Count)
            {
                var tmp = new playerStatusDetail();
                tmp.KeyName = playerBasicData.status_Value[i].KeyName;
                tmp.val = playerBasicData.status_Value[i].val;
                totalEquip_PlayerStatus_Val.Add(tmp);
            }
            else
            {
                totalEquip_PlayerStatus_Val[i].val = playerBasicData.status_Value[i].val;
            }
        }
    }

    void calc_PlayerVal_EquipDataVal()
    {
        // 把 playerBasicData的val與bodyEquipData的val加總
        for (int i = 0; i < playerBasicData.status_Value.Count; i++)
        {
            //    Debug.Log(playerBasicData.status_Value[i].KeyName);
            //    Debug.Log(totalEquipVal[i].KeyName);
#if UNITY_EDITOR
            if (totalEquipVal.Count != 0)
            {
                if (playerBasicData.status_Value[i].KeyName != totalEquipVal[i].KeyName)
                {
                    Debug.Log("玩家基礎數值的key與總裝備的key有錯");
                }
            }

#endif
            var speedCalcNum = playerBasicData.status_Value[i].val * (1 + (totalEquipVal[i].val / 100)); //速度計算
            var cdCalcNum = playerBasicData.status_Value[i].val / (1 + (totalEquipVal[i].val / 100)); //CD計算
            // 總裝備最一開始用ADD的方式加入
            if (totalEquip_PlayerStatus_Val.Count != playerBasicData.status_Value.Count)
            {
                var tmp = new playerStatusDetail();
                tmp.KeyName = playerBasicData.status_Value[i].KeyName;

                switch (i)
                {
                    case (int)equipList.abilityVector2Data.movespeed:
                        tmp.val = speedCalcNum;
                        break;
                    case ((int)equipList.abilityVector2Data.attackspeed):
                        tmp.val = speedCalcNum;
                        break;
                    case ((int)equipList.abilityVector2Data.castSpeed):
                        tmp.val = speedCalcNum;
                        break;
                    case ((int)equipList.abilityVector2Data.weaveSpeed):
                        tmp.val = speedCalcNum;
                        break;
                    case ((int)equipList.abilityVector2Data.flashSpeed):
                        tmp.val = speedCalcNum;
                        break;
                    case ((int)equipList.abilityVector2Data.flashAttackSpeed):
                        tmp.val = speedCalcNum;
                        break;
                    case ((int)equipList.abilityVector2Data.flyAttackSpeed):
                        tmp.val = speedCalcNum;
                        break;
                    //   
                    case ((int)equipList.abilityVector2Data.weaveCD):
                        tmp.val = cdCalcNum;
                        break;
                    case ((int)equipList.abilityVector2Data.flashCD):
                        tmp.val = cdCalcNum;
                        break;
                    case ((int)equipList.abilityVector2Data.lightPowerCD):
                        tmp.val = cdCalcNum;
                        break;
                    case ((int)equipList.abilityVector2Data.flashAttackCD):
                        tmp.val = cdCalcNum;
                        break;
                    case ((int)equipList.abilityVector2Data.flyAttackCD):
                        tmp.val = cdCalcNum;
                        break;
                    case ((int)equipList.abilityVector2Data.SneakCD):
                        tmp.val = cdCalcNum;
                        break;

                    // 

                    case ((int)equipList.abilityVector2Data.weave_reduce):
                        tmp.val = cdCalcNum;
                        break;
                    case ((int)equipList.abilityVector2Data.lightPowerDuration):
                        tmp.val = cdCalcNum;
                        break;
                    case ((int)equipList.abilityVector2Data.lightPower_MaxIntensity):
                        tmp.val = cdCalcNum;
                        break;
                    case ((int)equipList.abilityVector2Data.lightPower_MaxRadius):
                        tmp.val = cdCalcNum;
                        break;
                    case ((int)equipList.abilityVector2Data.SneakDuration):
                        tmp.val = cdCalcNum;
                        break;
                    case ((int)equipList.abilityVector2Data.Sneak_PrepareTime):
                        tmp.val = cdCalcNum;
                        break;
                    //   
                    case ((int)equipList.abilityVector2Data.criticalChance):
                        tmp.val = playerBasicData.status_Value[i].val + totalEquipVal[i].val;
                        if (tmp.val > 100)
                        {
                            tmp.val = 100;
                        }
                        break;
                    case ((int)equipList.abilityVector2Data.attackDamage_float):
                        tmp.val = playerBasicData.status_Value[i].val + totalEquipVal[i].val;
                        tmp.val = (float.Parse(tmp.val.ToString("0.000")));
                        break;
                    default://傷害
                        tmp.val = playerBasicData.status_Value[i].val + totalEquipVal[i].val;
                        break;
                }

                totalEquip_PlayerStatus_Val.Add(tmp);
            }
            else
            {

                switch (i)
                {
                    case (int)equipList.abilityVector2Data.movespeed:
                        totalEquip_PlayerStatus_Val[i].val = speedCalcNum;
                        break;
                    case ((int)equipList.abilityVector2Data.attackspeed):
                        totalEquip_PlayerStatus_Val[i].val = speedCalcNum;
                        break;
                    case ((int)equipList.abilityVector2Data.castSpeed):
                        totalEquip_PlayerStatus_Val[i].val = speedCalcNum;
                        break;
                    case ((int)equipList.abilityVector2Data.weaveSpeed):
                        totalEquip_PlayerStatus_Val[i].val = speedCalcNum;
                        break;
                    case ((int)equipList.abilityVector2Data.flashSpeed):
                        totalEquip_PlayerStatus_Val[i].val = speedCalcNum;
                        break;
                    case ((int)equipList.abilityVector2Data.flashAttackSpeed):
                        totalEquip_PlayerStatus_Val[i].val = speedCalcNum;
                        break;
                    case ((int)equipList.abilityVector2Data.flyAttackSpeed):
                        totalEquip_PlayerStatus_Val[i].val = speedCalcNum;
                        break;
                    //   
                    case ((int)equipList.abilityVector2Data.weaveCD):
                        totalEquip_PlayerStatus_Val[i].val = cdCalcNum;
                        break;
                    case ((int)equipList.abilityVector2Data.flashCD):
                        totalEquip_PlayerStatus_Val[i].val = cdCalcNum;
                        break;
                    case ((int)equipList.abilityVector2Data.lightPowerCD):
                        totalEquip_PlayerStatus_Val[i].val = cdCalcNum;
                        break;
                    case ((int)equipList.abilityVector2Data.flashAttackCD):
                        totalEquip_PlayerStatus_Val[i].val = cdCalcNum;
                        break;
                    case ((int)equipList.abilityVector2Data.flyAttackCD):
                        totalEquip_PlayerStatus_Val[i].val = cdCalcNum;
                        break;
                    case ((int)equipList.abilityVector2Data.SneakCD):
                        totalEquip_PlayerStatus_Val[i].val = cdCalcNum;
                        break;

                    // 

                    case ((int)equipList.abilityVector2Data.weave_reduce):
                        totalEquip_PlayerStatus_Val[i].val = cdCalcNum;
                        break;
                    case ((int)equipList.abilityVector2Data.lightPowerDuration):
                        totalEquip_PlayerStatus_Val[i].val = cdCalcNum;
                        break;
                    case ((int)equipList.abilityVector2Data.lightPower_MaxIntensity):
                        totalEquip_PlayerStatus_Val[i].val = cdCalcNum;
                        break;
                    case ((int)equipList.abilityVector2Data.lightPower_MaxRadius):
                        totalEquip_PlayerStatus_Val[i].val = cdCalcNum;
                        break;
                    case ((int)equipList.abilityVector2Data.SneakDuration):
                        totalEquip_PlayerStatus_Val[i].val = cdCalcNum;
                        break;
                    case ((int)equipList.abilityVector2Data.Sneak_PrepareTime):
                        totalEquip_PlayerStatus_Val[i].val = cdCalcNum;
                        break;
                    //

                    case ((int)equipList.abilityVector2Data.criticalChance):
                        totalEquip_PlayerStatus_Val[i].val = playerBasicData.status_Value[i].val + totalEquipVal[i].val;
                        if (totalEquip_PlayerStatus_Val[i].val > 100)
                        {
                            totalEquip_PlayerStatus_Val[i].val = 100;
                        }
                        break;
                    case ((int)equipList.abilityVector2Data.attackDamage_float):
                        totalEquip_PlayerStatus_Val[i].val = playerBasicData.status_Value[i].val + totalEquipVal[i].val;
                        totalEquip_PlayerStatus_Val[i].val = (float.Parse(totalEquip_PlayerStatus_Val[i].val.ToString("0.000")));
                        break;
                    default://傷害
                        totalEquip_PlayerStatus_Val[i].val = playerBasicData.status_Value[i].val + totalEquipVal[i].val;
                        break;
                }


            }
        }
    }

    // 把計算好的數值，塞入playerController
    public void totalEquip_PlayerStatusVal_toPlayerController()
    {
        player_controll = GameObject.Find("Player").GetComponent<playerController>();

        player_controll.castSpeed = totalEquip_PlayerStatus_Val[(int)equipList.abilityVector2Data.castSpeed].val;
        player_controll.weaveSpeed = totalEquip_PlayerStatus_Val[(int)equipList.abilityVector2Data.weaveSpeed].val;
        player_controll.weaveCD = totalEquip_PlayerStatus_Val[(int)equipList.abilityVector2Data.weaveCD].val;
        player_controll.weave_reduce = totalEquip_PlayerStatus_Val[(int)equipList.abilityVector2Data.weave_reduce].val;
        player_controll.flashCD = totalEquip_PlayerStatus_Val[(int)equipList.abilityVector2Data.flashCD].val;
        player_controll.flashSpeed = totalEquip_PlayerStatus_Val[(int)equipList.abilityVector2Data.flashSpeed].val;
        player_controll.lightPowerCD = totalEquip_PlayerStatus_Val[(int)equipList.abilityVector2Data.lightPowerCD].val;
        player_controll.lightPowerDuration = totalEquip_PlayerStatus_Val[(int)equipList.abilityVector2Data.lightPowerDuration].val;
        player_controll.lightPower_MaxIntensity = totalEquip_PlayerStatus_Val[(int)equipList.abilityVector2Data.lightPower_MaxIntensity].val;
        player_controll.lightPower_MaxRadius = totalEquip_PlayerStatus_Val[(int)equipList.abilityVector2Data.lightPower_MaxRadius].val;
        player_controll.Sneak_PrepareTime = totalEquip_PlayerStatus_Val[(int)equipList.abilityVector2Data.Sneak_PrepareTime].val;
        player_controll.SneakCD = totalEquip_PlayerStatus_Val[(int)equipList.abilityVector2Data.SneakCD].val;
        player_controll.SneakDuration = totalEquip_PlayerStatus_Val[(int)equipList.abilityVector2Data.SneakDuration].val;
        player_controll.flashAttackCD = totalEquip_PlayerStatus_Val[(int)equipList.abilityVector2Data.flashAttackCD].val;
        player_controll.flashAttackSpeed = totalEquip_PlayerStatus_Val[(int)equipList.abilityVector2Data.flashAttackSpeed].val;
        player_controll.flyAttackCD = totalEquip_PlayerStatus_Val[(int)equipList.abilityVector2Data.flyAttackCD].val;
        player_controll.flyAttackSpeed = totalEquip_PlayerStatus_Val[(int)equipList.abilityVector2Data.flyAttackSpeed].val;

        player_controll.basicHP = totalEquip_PlayerStatus_Val[(int)equipList.abilityVector2Data.basicHP].val;
        player_controll.movespeed = totalEquip_PlayerStatus_Val[(int)equipList.abilityVector2Data.movespeed].val;
        player_controll.attackspeed = totalEquip_PlayerStatus_Val[(int)equipList.abilityVector2Data.attackspeed].val;
        player_controll.attackDamage = totalEquip_PlayerStatus_Val[(int)equipList.abilityVector2Data.attackDamage].val;
        player_controll.criticalChance = totalEquip_PlayerStatus_Val[(int)equipList.abilityVector2Data.criticalChance].val;
        player_controll.criticalDamage = totalEquip_PlayerStatus_Val[(int)equipList.abilityVector2Data.criticalDamage].val;
        player_controll.attackDamage_float = totalEquip_PlayerStatus_Val[(int)equipList.abilityVector2Data.attackDamage_float].val;
        player_controll.isLucky = totalEquip_PlayerStatus_Val[(int)equipList.abilityVector2Data.isLucky].val;

    }


    // 把加總的val塞入 statusValueDescript 裡面生成的object，用 a+b的方式呈現
    void totalPlayerVal_toDescript()
    {

        // #if UNITER_EDITOR
        //         if (statusValueDescript.transform.childCount != totalEquip_PlayerStatus_Val.Count)
        //         {
        //             Debug.Log("敘述生成錯誤");
        //             return;
        //         }
        // #endif
        // inventoryDescriptLangData
        for (int i = 0; i < totalEquip_PlayerStatus_Val.Count; i++)
        {
            var key = totalEquip_PlayerStatus_Val[i].KeyName;
            string descriptText = "";

            if (inventoryDescriptLangData.data[i].KeyName == totalEquip_PlayerStatus_Val[i].KeyName)
            {
                descriptText = inventoryDescriptLangData.data[i].Lang + " " + totalEquip_PlayerStatus_Val[i].val.ToString();
            }
            else
            {
                for (int j = 0; j < inventoryDescriptLangData.data.Count; j++)
                {
                    if (inventoryDescriptLangData.data[j].KeyName == totalEquip_PlayerStatus_Val[i].KeyName)
                    {
                        descriptText = inventoryDescriptLangData.data[j].Lang + " " + totalEquip_PlayerStatus_Val[i].val.ToString();
                    }
                }
                // descriptText = "";
            }

            statusValueDescript.transform.Find(key).GetComponent<TMP_Text>().text = descriptText;



            if (totalEquip_PlayerStatus_Val[i].val == 0)
            {
                statusValueDescript.transform.Find(key).gameObject.SetActive(false);
            }
            else
            {
                statusValueDescript.transform.Find(key).gameObject.SetActive(true);
            }
        }
    }

}
