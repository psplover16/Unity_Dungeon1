using System.Collections;
using System.Collections.Generic;
using UnityEngine;
// using UnityEngine.UI;  //<Text>
using TMPro;  //<TMP_Text>
public class playerWeapon : MonoBehaviour
{
    public GameObject criticalNotice;
    float basicAttackDamage => GetComponentInParent<playerController>().attackDamage;//基礎攻擊傷害
    float attackDamage_float => GetComponentInParent<playerController>().attackDamage_float;//攻擊傷害浮點數_ 最小值/最大值，基礎是0.1。其他靠裝備
    float isLucky => GetComponentInParent<playerController>().isLucky;//幸運次數
    // 
    float thisAttackDamage;

    private void OnTriggerEnter2D(Collider2D other)
    {
// Debug.Log(other.name);
        // 武器碰到怪物，怪物受傷
        if (other.CompareTag("enemy"))
        {


            thisAttackDamage = 0;
            // 計算基礎傷害    
            calculateThisAttackDamage();    // 計算浮點計算過後的傷害(含幸運次數也算了)
            checkCritical();
            other.GetComponentInParent<enemy>().HP -= thisAttackDamage;


            // 飛翔斬用，刪除被砍過的敵人
            if (GetComponentInParent<playerController>().roomEnemyList.Count > 0)
            {
                GetComponentInParent<playerController>().roomEnemyList.Remove(other.GetComponentInParent<enemy>());
            }


        }
    }


    // 計算浮點過後的傷害
    void calculateThisAttackDamage()
    {
        for (int i = 0; i <= isLucky; i++)
        {
            float Multiple;
            if (attackDamage_float > -attackDamage_float)
            {
                Multiple = Random.Range(1 - attackDamage_float, 1 + attackDamage_float);
            }
            else
            {
                Multiple = Random.Range(1 + attackDamage_float, 1 - attackDamage_float);
            }

            if (basicAttackDamage * Multiple > thisAttackDamage)
            {
                thisAttackDamage = basicAttackDamage * Multiple;
            }

        }
    }

    // 判斷有無觸發爆擊，有的話，要顯示紅字提示
    void checkCritical()
    {
        int checkCriticalTemp = Random.Range(0, 100);
        if (checkCriticalTemp < GetComponentInParent<playerController>().criticalChance)
        {
            // 爆
            criticalNotice.SetActive(true);
            thisAttackDamage *= (100 + GetComponentInParent<playerController>().criticalDamage) / 100;

            if (criticalNotice.activeSelf)
            {
                criticalNotice.GetComponent<fadeNotice>().BasicOpcity_BG_now = criticalNotice.GetComponent<fadeNotice>().BasicOpcity_BG;
                criticalNotice.GetComponent<fadeNotice>().BasicOpcity_Text_now = criticalNotice.GetComponent<fadeNotice>().BasicOpcity_Text;
            }
            criticalNotice.GetComponent<TMP_Text>().text = thisAttackDamage.ToString("0.000");
            cameraController.instance.shake = 0.1f;
            cameraController.instance.shakeAmount = 0.01f;
        }
        return;
    }
}
