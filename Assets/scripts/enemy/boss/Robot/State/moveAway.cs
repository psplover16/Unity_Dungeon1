using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class moveAway : MonoBehaviour
{
    Animator animator => transform.Find("PIC").GetComponent<Animator>();
    float monsterSp => GetComponentInParent<enemy>().monsterSpeed;
    float MoveSpeed_Basic => GetComponent<Robot>().MoveSpeed_Basic;
    float MoveSpeed_increased => GetComponent<Robot>().MoveSpeed_increased;
    enemy enemyData => GetComponentInParent<enemy>();
    Robot RobotData => GetComponent<Robot>();
    Vector3 tempEnemyPos => GetComponent<Robot>().tempEnemyPos;

    public IEnumerator moveAwayAction()
    {
        //會變用單例
        // Robot.instance

        animator.SetBool("move", true);
        animator.SetFloat("monsterSpeed", monsterSp);
        animator.SetFloat("whichAction", 0);

        yield return new WaitForSeconds(1 / monsterSp);
        RobotData.facePlayer();
        // 移動位置
        // 1.遠離player
        // 2.機器人方向要面對player

        // 若一開始沒靠近牆壁，移動到靠牆位置處

        // 重置目前速度
        Robot.instance.MoveSpeed_Now = MoveSpeed_Basic;
        // 移動到靠近左右的牆壁上
        if (!Robot.instance.isTouchWall_Right && !Robot.instance.isTouchWall_Left)
        {
            while (!Robot.instance.isTouchWall_Right && !Robot.instance.isTouchWall_Left)
            {
                if (transform.position.x > Robot.instance.playerTrans.position.x)
                {
                    Robot.instance.MoveSpeed_Now +=
                        MoveSpeed_increased * Time.deltaTime * monsterSp;
                    if (Robot.instance.isTouchWall_Top || Robot.instance.isTouchWall_Bottm)
                    {
                        transform.position = Vector3.MoveTowards(
                            transform.position,
                            new Vector3(
                                tempEnemyPos.x + enemyData.enemyMaxDistanceX[1],
                                tempEnemyPos.y,
                                0
                            ),
                            Robot.instance.MoveSpeed_Now * Time.deltaTime
                        );
                    }
                    else
                    {
                        transform.position = Vector3.MoveTowards(
                            transform.position,
                            new Vector3(
                                tempEnemyPos.x + enemyData.enemyMaxDistanceX[1],
                                Robot.instance.playerTrans.position.y,
                                0
                            ),
                            Robot.instance.MoveSpeed_Now * Time.deltaTime
                        );
                    }
                }
                else
                {
                    Robot.instance.MoveSpeed_Now +=
                        MoveSpeed_increased * Time.deltaTime * monsterSp;

                    if (Robot.instance.isTouchWall_Top || Robot.instance.isTouchWall_Bottm)
                    {
                        transform.position = Vector3.MoveTowards(
                            transform.position,
                            new Vector3(
                                tempEnemyPos.x + enemyData.enemyMaxDistanceX[0],
                                tempEnemyPos.y,
                                0
                            ),
                            Robot.instance.MoveSpeed_Now * Time.deltaTime
                        );
                    }
                    else
                    {
                        transform.position = Vector3.MoveTowards(
                            transform.position,
                            new Vector3(
                                tempEnemyPos.x + enemyData.enemyMaxDistanceX[0],
                                Robot.instance.playerTrans.position.y,
                                0
                            ),
                            Robot.instance.MoveSpeed_Now * Time.deltaTime
                        );
                    }
                }
                RobotData.changeDirction();
                yield return null;
            }

            yield return new WaitForSeconds(1 / monsterSp);
            RobotData.facePlayer();
            int tempAct = Random.Range(2, 6); //0511
            // int tempAct = 2; //0511
            // 只要不是移動攻擊，就把移動給關掉
            animator.SetBool("move", false);
            // if ((tempAct != 2))
            // {
            //     animator.SetBool("move", false);
            // }
            // else if (tempAct != 5)
            // {
            //     animator.SetBool("move", false);
            // }
            RobotData.changeState((Robot.State)tempAct);
        }
        else
        {
            // 若有靠牆壁，則移動到場地正中間
            while (transform.position != tempEnemyPos)
            {
                Robot.instance.MoveSpeed_Now += MoveSpeed_increased * Time.deltaTime;
                transform.position = Vector3.MoveTowards(
                    transform.position,
                    tempEnemyPos,
                    Robot.instance.MoveSpeed_Now * Time.deltaTime * monsterSp
                );
                RobotData.changeDirction();
                yield return null;
            }
            RobotData.facePlayer();
            animator.SetBool("move", false);
            yield return new WaitForSeconds(1 / monsterSp);
            // 召喚小怪(summon) 或是 回到idle (0或8)
            RobotData.changeState((Robot.State)(0));
            // changeState((State)(Random.Range(0, 2) * 8)); //0511
        }
    }
}
