using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class handGunAttack : MonoBehaviour
{
    Animator animator => transform.Find("PIC").GetComponent<Animator>();
    float monsterSp => GetComponentInParent<enemy>().monsterSpeed; //  怪物整體速度
    float MoveSpeed_Basic => GetComponent<Robot>().MoveSpeed_Basic;
    float MoveSpeed_increased => GetComponent<Robot>().MoveSpeed_increased;
    enemy enemyData => GetComponentInParent<enemy>();
    Robot RobotData => GetComponent<Robot>();
    Vector3 tempEnemyPos => GetComponent<Robot>().tempEnemyPos;


    [Header("handGunAttack持續時間")]
    public float handGunAttackDuration;
    [Header("子彈初始速度")]
    public float bulletSpeed;

    float handGunAttackDuration_Now;
    bool shot;
    // float secBasic = 0.2f;
    // float sec;
    // public float shootSpeed;

    private void FixedUpdate()
    {
              if (enemyData.HP<=0)
        {
            return;
        }
        // 瞄準
        if (shot)
        {
            handGunAttackDuration_Now += Time.fixedDeltaTime;
            Vector3 tempAimPosition = new Vector3();
            tempAimPosition = new Vector3(
                transform.position.x,
                Robot.instance.playerTrans.position.y,
                0
            );
            // 機器人若位置與玩家相同，有一部分會超出牆壁。需要補正

            if (
                Robot.instance.playerTrans.position.y
                < tempEnemyPos.y + enemyData.enemyMaxDistanceY[0]
            )
            {
                tempAimPosition.y = tempEnemyPos.y + enemyData.enemyMaxDistanceY[0];
            }
            if (
                Robot.instance.playerTrans.position.y
                > tempEnemyPos.y + enemyData.enemyMaxDistanceY[1]
            )
            {
                tempAimPosition.y = tempEnemyPos.y + enemyData.enemyMaxDistanceY[1]; //上面
            }

            // 機器人移動
            transform.position = Vector3.MoveTowards(
                transform.position,
                tempAimPosition,
                Robot.instance.MoveSpeed_Now * Time.fixedDeltaTime * monsterSp
            );
            // 射擊
            // if (sec > shootSpeed)
            // {
            //     RobotBulletController.instance.getBullet(
            //         Robot.instance.RobotFaceDir,
            //         bulletSpeed * monsterSp
            //     );
            //     sec = 0;
            //     handGunAttackDuration_Now += Time.fixedDeltaTime;
            // }
            // else
            // {
            //     sec += Time.fixedDeltaTime;
            // }
        }
        else
        {
            handGunAttackDuration_Now = 0;
        }
    }

    public IEnumerator handGunAttackAction()
    {
        Robot.instance.MoveSpeed_Now = MoveSpeed_Basic;
        // [Header("機器人面對方向，1是朝向右邊，-1是朝向左邊")]
        RobotData.facePlayer();
        yield return new WaitForSeconds(1 / monsterSp);
        animator.SetFloat("whichAction", 0);
        animator.SetBool("handGun", true);
        shot = true;
        while (handGunAttackDuration_Now <= handGunAttackDuration * monsterSp)
        {
            shot = true;

            // 慢慢跟隨player
            yield return null;
        }
        shot = false;
        animator.SetFloat("whichAction", 0);
        animator.SetBool("handGun", false);
        yield return new WaitForSeconds(1 / monsterSp);

        RobotData.changeState(Robot.State.idle);
        // yield return null;
    }


}
