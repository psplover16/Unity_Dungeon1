using System.Collections;
using System.Collections.Generic;
using UnityEngine;
[CreateAssetMenu(fileName = "skillGetStatus", menuName = "Status Value/new skillGetStatus")]
public class skillGetStatus : ScriptableObject
{
    public enum skillType
    {
        swordWeaveStatus,
        flashStatus,
        lightPowerStatus,
        flashAttackStatus,
        sneakStatus,
        flyAttackStatus,
        recoverStatus,
        healStatus,
        hardStatus,
        damageUpStatus,
        attackSpeedUpStatus,
        moveSpeedUpStatus,
        KishinStatus
    };
    public List<skillDetail> AllSkill;




}
[System.Serializable]
public class skillDetail
{
    public string skillName;
    public bool getStatus;
    // public Sprite sprite;
    // [TextArea]
    // public string descript;
    [Header("快捷鍵")]
    public KeyCode hotKey;
}