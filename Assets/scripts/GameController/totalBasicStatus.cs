using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
public class totalBasicStatus : MonoBehaviour
{
    // 放技能CD的地方
    public static totalBasicStatus instance;
    public GameObject skillUI;
    public skillData skill_Data;
    public skillGetStatus skill_GetStatus;

    public GameObject weaveCD_UI, flashCD_UI, lightPowerCD_UI, lightPowerDuration_UI, SneakCD_UI, SneakDuration_UI, flashAttackCD_UI, flyAttackCD_UI;
    private void Awake()
    {
        instance = this;
    }
    private void OnEnable()
    {
        for (int i = 0; i < skill_Data.AllSkillData.Count; i++)
        {
            GameObject tmp = Instantiate(skillUI);
            tmp.name = skill_Data.AllSkillData[i].skillName;
            tmp.transform.GetChild(0).GetComponent<Image>().sprite = skill_Data.AllSkillData[i].sprite;
            tmp.transform.GetChild(1).GetComponent<Image>().sprite = skill_Data.AllSkillData[i].sprite;

            tmp.transform.SetParent(transform);
            tmp.transform.localScale=new Vector3(1,1,1);
        }
        changeStatus();
    }

    void Start()
    {
        weaveCD_UI = transform.Find(skill_GetStatus.AllSkill[(int)skillGetStatus.skillType.swordWeaveStatus].skillName).Find("main").gameObject;
        flashCD_UI = transform.Find(skill_GetStatus.AllSkill[(int)skillGetStatus.skillType.flashStatus].skillName).Find("main").gameObject;

        lightPowerCD_UI = transform.Find(skill_GetStatus.AllSkill[(int)skillGetStatus.skillType.lightPowerStatus].skillName).Find("main").gameObject;
        lightPowerDuration_UI = transform.Find(skill_GetStatus.AllSkill[(int)skillGetStatus.skillType.lightPowerStatus].skillName).Find("num").gameObject;

        SneakCD_UI = transform.Find(skill_GetStatus.AllSkill[(int)skillGetStatus.skillType.sneakStatus].skillName).Find("main").gameObject;
        SneakDuration_UI = transform.Find(skill_GetStatus.AllSkill[(int)skillGetStatus.skillType.sneakStatus].skillName).Find("num").gameObject;

        flashAttackCD_UI = transform.Find(skill_GetStatus.AllSkill[(int)skillGetStatus.skillType.flashAttackStatus].skillName).Find("main").gameObject;
        flyAttackCD_UI = transform.Find(skill_GetStatus.AllSkill[(int)skillGetStatus.skillType.flyAttackStatus].skillName).Find("main").gameObject;
    }

    // Update is called once per frame
    void Update()
    {
        // changeStatus();
    }
    public void changeStatus()
    {

        for (int i = 0; i < skill_GetStatus.AllSkill.Count; i++)
        {
            transform.GetChild(i).gameObject.SetActive(skill_GetStatus.AllSkill[i].getStatus);
        }

    }

    public void refreshCD(float light, float flash, float weave, float flashAttack, float sneak, float flyAttack)
    {
        lightPowerCD_UI.GetComponent<Image>().fillAmount = light;
        flashCD_UI.GetComponent<Image>().fillAmount = flash;
        weaveCD_UI.GetComponent<Image>().fillAmount = weave;
        flashAttackCD_UI.GetComponent<Image>().fillAmount = flashAttack;
        SneakCD_UI.GetComponent<Image>().fillAmount = sneak;
        flyAttackCD_UI.GetComponent<Image>().fillAmount = flyAttack;

    }
    public void refreshDuration(float light, float sneak)
    {
        lightPowerDuration_UI.GetComponent<Text>().text = Mathf.Round(light).ToString();
        SneakDuration_UI.GetComponent<Text>().text = Mathf.Round(sneak).ToString();

    }
}

