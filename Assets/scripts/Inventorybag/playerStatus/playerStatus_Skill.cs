using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class playerStatus_Skill : MonoBehaviour
{
    public skillData skill_Data;
    public skillGetStatus skill_GetStatus;
    public static playerStatus_Skill instance;

    private void Awake()
    {
        instance = this;
    }

    private void Start()
    {
        closeAllSkillImg();
        hotKeyDataToPic_skill();
    }

    // 關閉全部圖形
    void closeAllSkillImg()
    {
        Image[] allChild = GetComponentsInChildren<Image>();
        foreach (var item in allChild)
        {
            if (item.gameObject.name == "Image")
            {
                item.gameObject.SetActive(false);
            }
            else
            {
                item.GetComponent<playerStatus_Skill_Each>().enabled = false;
            }
        }
    }

    public void hotKeyDataToPic_skill()
    {
        closeAllSkillImg();
        // 對應技能儲存庫，把技能轉成圖片
        for (int i = 0; i < skill_Data.AllSkillData.Count; i++)
        {
            if (skill_GetStatus.AllSkill[i].hotKey != KeyCode.None)
            {
                transform
                    .Find(skill_GetStatus.AllSkill[i].hotKey.ToString())
                    .GetChild(0)
                    .GetComponent<Image>().sprite = skill_Data.AllSkillData[i].sprite;
                transform
                    .Find(skill_GetStatus.AllSkill[i].hotKey.ToString())
                    .GetChild(0)
                    .gameObject.SetActive(true);
                transform
                    .Find(skill_GetStatus.AllSkill[i].hotKey.ToString())
                    .GetComponent<playerStatus_Skill_Each>().skillDataNum = i;
                transform
                    .Find(skill_GetStatus.AllSkill[i].hotKey.ToString())
                    .GetComponent<playerStatus_Skill_Each>().enabled = true;
            }
        }
    }
}
