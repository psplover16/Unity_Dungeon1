using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
public class inventoryBag_Skill : MonoBehaviour
{
    public static inventoryBag_Skill instance;
    [Header("技能資訊")]
    public skillGetStatus skill_GetStatus;
    public skillData skill_Data;
    [Header("技能在背包放置處")]
    public Transform skillPageImg_Pos;
    [Header("空技能格")]
    public GameObject Box;

    private void Awake()
    {
        instance = this;
    }
    void Start()
    {
        // startGame();
    }
    public void startGame()
    {
        importSkillImg_inventoryBag();
        turnOnOff_InventoryBagSkil();
    }
    // Update is called once per frame
    void Update()
    {
        // turnOnOff_InventoryBagSkil(); //放在觸發區
    }

    void importSkillImg_inventoryBag()
    {
        // 1.生成
        // 2.塞入圖片


        for (int i = 0; i < skill_Data.AllSkillData.Count; i++)
        {
            GameObject tmp = Instantiate(Box);
            tmp.name = skill_Data.AllSkillData[i].skillName;
            tmp.GetComponentInChildren<Image>().sprite = skill_Data.AllSkillData[i].sprite;
            tmp.GetComponentInChildren<Image>().gameObject.SetActive(true);
            tmp.GetComponent<skillDrag>().skillDataNum = i;
            tmp.transform.SetParent(skillPageImg_Pos);
            tmp.transform.localScale = new Vector3(1, 1, 1);
        }

    }

    // 決定是否打開 該技能格子
    public void turnOnOff_InventoryBagSkil()
    {
        for (int i = 0; i < skill_GetStatus.AllSkill.Count; i++)
        {
            if (skill_GetStatus.AllSkill[i].getStatus && skill_GetStatus.AllSkill[i].hotKey == KeyCode.None)
            {
                skillPageImg_Pos.Find(skill_GetStatus.AllSkill[i].skillName).gameObject.SetActive(true);
            }
            else
            {
                skillPageImg_Pos.Find(skill_GetStatus.AllSkill[i].skillName).gameObject.SetActive(false);
            }

        }
    }











}
