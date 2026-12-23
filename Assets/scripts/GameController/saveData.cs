using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class saveData : MonoBehaviour
{
    // Start is called before the first frame update
    void Start() { }

    // Update is called once per frame
    void Update() { }
}

// 要儲存的格式：
// 1.獲得技能的狀態?>>是否獲得該技能
// 基礎面板>>儲存
// 技能獲得狀態
// [System.Serializable]
// public class skillGetStatus
// {
//     public bool swordWeaveStatus;
//     public bool flashStatus;
//     public bool lightPowerStatus;
//     public bool flashAttackStatus;
//     public bool sneakStatus;
//     public bool flyAttackStatus;
// }

// 基礎面板
// [System.Serializable]
// public class basicStatusValue
// {
//     public float movespeed; //移動速動
//     public float attackspeed; //攻擊速度
//     public float attackDamage; //攻擊傷害
//     public float castSpeed; //施法速度

//     public float weaveSpeed; //衝擊波速度
//     public float weaveCD; //衝擊波基礎CD
//     public float weave_reduce;//衝擊波傷害減免 //原本傷害除以多少

//     public float flashCD; //瞬移基礎CD
//     public float flashSpeed; //瞬移速度
//     public float lightPowerCD; //光源基礎CD
//     public float lightPowerDuration; //光源基礎持續時間
//     public float lightPower_MaxIntensity; // 光源亮度
//     public float lightPower_MaxRadius; // 光源照亮範圍

//     //閃打
//     public float flashAttackCD; //閃打基礎CD
//     public float flashAttackSpeed; //閃打攻擊速度
//     // 飛翔斬
//     public float flyAttackCD; //飛翔斬基礎CD
//     public float flyAttackSpeed; //飛翔斬攻擊速度倍率>>>>基礎攻速*上倍率 

//     // 隱形
//     public float Sneak_PrepareTime; //隱形施法時間
//     public float SneakCD; //隱形基礎CD

//     public float SneakDuration; //隱形基礎持續時間


//     public float basicHP; //基礎血量
//     public float criticalChance;//爆擊機率
//     public float criticalDamage;//爆擊加成
//     public float attackDamage_float;//攻擊傷害浮點數_ 最小值/最大值
//     public bool isLucky;//幸運>>>浮點數會判斷多次，挑選最大值
// }


// 技能獲得加成,開啟技能才有加乘
[System.Serializable]
public class skillValueStatus
{
    public float movespeed; //移動速動
    public float attackspeed; //攻擊速度
    public float attackDamage; //攻擊傷害
    public float castSpeed; //施法速度

    public float weaveSpeed; //衝擊波速度
    public float weaveCD; //衝擊波基礎CD
    public float weave_reduce;//衝擊波傷害減免 //原本傷害除以多少
    public float flashCD; //瞬移基礎CD
    public float flashSpeed; //瞬移速度
    public float lightPowerCD; //光源基礎CD
    public float lightPowerDuration; //光源基礎持續時間
    public float lightPower_MaxIntensity; // 光源亮度
    public float lightPower_MaxRadius; // 光源照亮範圍

    //閃打
    public float flashAttackCD; //閃打基礎CD
    public float flashAttackSpeed; //閃打攻擊速度
    // 飛翔斬
    public float flyAttackCD; //飛翔斬基礎CD
    public float flyAttackSpeed; //飛翔斬攻擊速度倍率>>>>基礎攻速*上倍率 
    // 隱形

    public float SneakCD; //隱形基礎CD

    public float SneakDuration; //隱形基礎持續時間

    public float Sneak_PrepareTime; //隱形施法時間
    public float basicHP; //基礎血量
    public float criticalChance;//爆擊機率
    public float criticalDamage;//爆擊加成
    public float attackDamage_float;//攻擊傷害浮點數_ 最小值/最大值
    public bool isLucky;//幸運>>>浮點數會判斷多次，挑選最大值
}