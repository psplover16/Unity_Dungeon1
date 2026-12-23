using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "new EquipList", menuName = "Status Value/new EquipList")]
public class equipList : ScriptableObject
{
    // 基礎裝備素質
    // 放在裝備列表，數值皆表示最大值，實際裝備素質=層數*最大值    
    public enum types
    {
        empty,
        head,
        body,
        ring,
        necklace,
        shoes,
        weapon
    }
    // [Header("種類")]
    // 25
    public enum abilityVector2Data
    {
        movespeed,//移動速度
        attackspeed,//攻擊速度
        attackDamage,//攻擊傷害
        castSpeed,//施法速度
        weaveSpeed,//衝擊波速度
        weaveCD,//衝擊波基礎CD
        weave_reduce,//衝擊波傷害減免 //原本傷害除以多少
        flashCD,//瞬移基礎CD
        flashSpeed, //瞬移速度
        lightPowerCD,//光源基礎CD
        lightPowerDuration,//光源基礎持續時間
        lightPower_MaxIntensity,// 光源照亮亮度
        lightPower_MaxRadius,//光源範圍
        flashAttackCD,//閃打基礎CD
        flashAttackSpeed,//閃打攻擊速度
        flyAttackCD,//飛翔斬基礎CD
        flyAttackSpeed,//飛翔斬攻擊速度倍率>>>>基礎攻速*上倍率 
        SneakCD,//隱形基礎CD
        SneakDuration,//隱形基礎持續時間
        Sneak_PrepareTime, //隱形施法時間
        basicHP,//基礎血量
        criticalChance,//爆擊機率
        criticalDamage,//爆擊加成
        attackDamage_float,//攻擊傷害浮點數_ 最小值/最大值 攻擊傷害的浮動數，攻擊傷害在 基礎傷害+- 該數值之間 Range(0, 1)
        isLucky//幸運>>>浮點數會判斷多次，挑選最大值
    }

    public types itemType;
    public List<Sprite> image;

    // 放在裝備列表，數值皆表示最大值，實際裝備素質=層數*最大值
    // 放在人物屬性列表，表示數性值
    // 放在總裝備列表，總屬性值

    [Header("放裝備素質")]
    public List<equipBasicVal> playerAbility;

}

[System.Serializable]
public class equipBasicVal
{
    public string KeyName;
    public float min;
    public float max;
}

