using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class bodyGunAttack : MonoBehaviour
{
    Animator animator => transform.Find("PIC").GetComponent<Animator>();
    float monsterSp => GetComponentInParent<enemy>().monsterSpeed; //  怪物整體速度
    float MoveSpeed_Basic => GetComponent<Robot>().MoveSpeed_Basic;
    float MoveSpeed_increased => GetComponent<Robot>().MoveSpeed_increased;
    enemy enemyData => GetComponentInParent<enemy>();
    Robot RobotData => GetComponent<Robot>();
    Vector3 tempEnemyPos => GetComponent<Robot>().tempEnemyPos;

    [Header("budyGunAttack持續時間")]
    public float bodyGunAttackDuration;
    [Header("衝擊波初始速度")]
    public float weaveSpeed;
    [Header("衝擊波加速度")]
    public float weaveAcceleration;


    float bodyGunAttackDuration_Now;
    bool shot;
    // float secBasic = 0.2f;
    // float sec;
    // public float shootSpeed;

    private void FixedUpdate()
    {
        if (enemyData.HP <= 0)
        {
            return;
        }
        // 瞄準
        if (shot)
        {
            bodyGunAttackDuration_Now += Time.fixedDeltaTime;


            // 機器人移動靠牆中間位置
            transform.position = Vector3.MoveTowards(
                transform.position,
                new Vector3(transform.position.x, tempEnemyPos.y, 0),
                Robot.instance.MoveSpeed_Now * Time.fixedDeltaTime * monsterSp
            );
            // // 射擊
            // if (sec > shootSpeed)
            // {
            //     robotWeaveController.instance.getWeave(
            //         Robot.instance.RobotFaceDir,
            //         weaveSpeed * monsterSp,
            //         weaveAcceleration
            //     );
            //     sec = 0;
            //     bodyGunAttackDuration_Now += Time.fixedDeltaTime;
            // }
            // else
            // {
            //     sec += Time.fixedDeltaTime;
            // }
        }
        else
        {
            bodyGunAttackDuration_Now = 0;
        }
    }

    public IEnumerator bodyGunAttackAction()
    {
        Robot.instance.MoveSpeed_Now = MoveSpeed_Basic;
        // [Header("機器人面對方向，1是朝向右邊，-1是朝向左邊")]
        RobotData.facePlayer();
        yield return new WaitForSeconds(1 / monsterSp);
        animator.SetBool("bodyGun", true);
        shot = true;
        while (bodyGunAttackDuration_Now <= bodyGunAttackDuration * monsterSp)
        {
            shot = true;
            // 慢慢跟隨player
            yield return null;
        }
        shot = false;
        animator.SetFloat("whichAction", 2);
        yield return new WaitForSeconds(1 / monsterSp);

        RobotData.changeState(Robot.State.idle);
        // yield return null;
    }


}
