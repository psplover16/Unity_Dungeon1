using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class playerStatus_Equip : MonoBehaviour
{
    public bodyEquipBag bodyEquip_Data;
    public statusValue playerStatus_Data;

    // public bodyEquipBag bodyEquip_Data;
    public static playerStatus_Equip instance;
    public GameObject playerEquipPos;

    private void Awake()
    {
        instance = this;
    }

    private void Start()
    {
        // startGame();
    }
    public void startGame()
    {
        bodyEquip_Data_Detail_Same_playerStatus_DataDetail();
        refreshEquip();
    }
    public void refreshEquip()
    {
        for (int i = 0; i < bodyEquip_Data.bodyitemList.Count; i++)
        {
            // bodyEquip_Data.bodyitemList[i];
            if (bodyEquip_Data.bodyitemList[i].itemType == equipList.types.empty)
            {
                playerEquipPos.transform.GetChild(i).Find("BG").gameObject.SetActive(true);
                playerEquipPos.transform.GetChild(i).Find("equip").gameObject.SetActive(false);
            }
            else
            {
                playerEquipPos.transform.GetChild(i).Find("BG").gameObject.SetActive(false);
                playerEquipPos.transform.GetChild(i).Find("equip").gameObject.SetActive(true);
                playerEquipPos.transform.GetChild(i).Find("equip").GetComponent<Image>().sprite =
                    bodyEquip_Data.bodyitemList[i].itemSprite;
                playerEquipPos.transform.GetChild(i).Find("equip").GetComponent<Image>().color =
                    bodyEquip_Data.bodyitemList[i].color;
            }
        }
    }

    // 把身上裝備的詳細素質部分，變成與身體素質相同，但值全部改為0
    // 只有身上裝備是空的，才要改 key
    public void bodyEquip_Data_Detail_Same_playerStatus_DataDetail()
    {
        for (int i = 0; i < bodyEquip_Data.bodyitemList.Count; i++)
        {
            if (bodyEquip_Data.bodyitemList[i].itemType == equipList.types.empty)
            {
                // Debug.Log(bodyEquip_Data.bodyitemList[i].itemAbility.Count);
                if (bodyEquip_Data.bodyitemList[i].itemAbility.Count == 0)
                {
                    for (int j = 0; j < playerStatus_Data.status_Value.Count; j++)
                    {
                        // Debug.Log(playerStatus_Dat。。a.status_Value[j].KeyName);
                        var tmpdetaildata = new playerStatusDetail();
                        tmpdetaildata.KeyName = playerStatus_Data.status_Value[j].KeyName;
                        tmpdetaildata.val = 0;
                        bodyEquip_Data.bodyitemList[i].itemAbility.Add(tmpdetaildata);

                    }
                }
                else
                {
                    for (int j = 0; j < playerStatus_Data.status_Value.Count; j++)
                    {
                        // Debug.Log(playerStatus_Dat。。a.status_Value[j].KeyName);

                        // 1.計算count

                        bodyEquip_Data.bodyitemList[i].itemAbility[j].KeyName =
                            playerStatus_Data.status_Value[j].KeyName;
                    }
                }

            }
        }
    }
}
