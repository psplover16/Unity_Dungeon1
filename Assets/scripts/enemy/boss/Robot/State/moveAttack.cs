using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class moveAttack : MonoBehaviour
{
    [Header("移動攻擊動畫速度")]
    public float moveAttackAniSpeed_Now; //moveAttack
    [Header("是否移動攻擊ing??")]
    public bool isMoveAttack;
    [Header("與機器人基礎傷害的倍率差")]
    public float multipleDamage;
    //
    Animator animator => transform.Find("PIC").GetComponent<Animator>();
    float monsterSp => GetComponentInParent<enemy>().monsterSpeed;
    float MoveSpeed_Basic => GetComponent<Robot>().MoveSpeed_Basic;
    float MoveSpeed_increased => GetComponent<Robot>().MoveSpeed_increased;
    enemy enemyData => GetComponentInParent<enemy>();
    Robot RobotData => GetComponent<Robot>();
    Vector3 tempEnemyPos => GetComponent<Robot>().tempEnemyPos;
    BoxCollider2D colliders => GetComponentInChildren<BoxCollider2D>();
   

    public IEnumerator moveAttackAction()
    {
        // Robot.instance.
        //
        RobotData.facePlayer();
        Robot.instance.MoveSpeed_Now = MoveSpeed_Basic;
        isMoveAttack = false;
        // 上下瞄準，超過0.5秒進行下一步
        float tempSec = 0;
        Vector3 tempAimPosition = new Vector3();
        // yield return new WaitForSeconds(11000);
        while (tempSec < 0.5f)
        {
            // 判斷，player是否在機器人腳下附近，若在腳下附近，則跑到正對面
            if (
                (
                    Robot.instance.playerTrans.position.x
                    <= colliders.bounds.center.x + colliders.bounds.size.x / 2
                )
                && (
                    Robot.instance.playerTrans.position.x
                    >= colliders.bounds.center.x - colliders.bounds.size.x / 2
                )
            )
            {
                if (Robot.instance.isTouchWall_Right)
                {
                    while (!Robot.instance.isTouchWall_Left)
                    {
                        Robot.instance.MoveSpeed_Now += MoveSpeed_increased * Time.deltaTime;
                        transform.position = Vector3.MoveTowards(
                            transform.position,
                            new Vector3(
                                tempEnemyPos.x + enemyData.enemyMaxDistanceX[0],
                                transform.position.y,
                                0
                            ),
                            Robot.instance.MoveSpeed_Now * Time.deltaTime * monsterSp
                        );
                        RobotData.changeDirction();
                        yield return null;
                    }
                }
                else if (Robot.instance.isTouchWall_Left)
                {
                    while (!Robot.instance.isTouchWall_Right)
                    {
                        Robot.instance.MoveSpeed_Now += MoveSpeed_increased * Time.deltaTime;
                        transform.position = Vector3.MoveTowards(
                            transform.position,
                            new Vector3(
                                tempEnemyPos.x + enemyData.enemyMaxDistanceX[1],
                                transform.position.y,
                                0
                            ),
                            Robot.instance.MoveSpeed_Now * Time.deltaTime * monsterSp
                        );
                        RobotData.changeDirction();
                        yield return null;
                    }
                }
                cameraController.instance.shake = 0.5f;
                cameraController.instance.shakeAmount = 0.05f;
                yield return new WaitForSeconds(1 / monsterSp);
                Robot.instance.MoveSpeed_Now = MoveSpeed_Basic;
                RobotData.facePlayer();
            }
            else
            {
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

                // 瞄準
                transform.position = Vector3.MoveTowards(
                    transform.position,
                    tempAimPosition,
                    Robot.instance.MoveSpeed_Now * Time.deltaTime * monsterSp
                );
                //

                // if (
                //     Robot.instance.playerTrans.position.y
                //     < tempEnemyPos.y + enemyData.enemyMaxDistanceY[0]
                // )
                // {
                //     tempSec += Time.deltaTime;
                // }
                // else if (
                //     Robot.instance.playerTrans.position.y
                //     > tempEnemyPos.y + enemyData.enemyMaxDistanceY[1]
                // )
                // {
                //     tempSec += Time.deltaTime;
                // }
                if (tempAimPosition.y != transform.position.y)
                {
                    tempSec = 0;
                }
                else
                {
                    tempSec += Time.deltaTime;
                }

                yield return null;
            }
        }

        RobotData.facePlayer();
        animator.SetBool("move", true);
        // 瞄準玩再判斷，player是否在機器人附近 //整個場地的3/5
        // 右邊貼到牆壁，
        if (Robot.instance.isTouchWall_Right)
        {
            // player是否在機器人附近 //整個場地的3/5，是的話，進入爆炸階段
            if (
                Robot.instance.playerTrans.position.x
                < tempEnemyPos.x
                    + enemyData.enemyMaxDistanceX[1]
                    - ((enemyData.enemyMaxDistanceX[1] - enemyData.enemyMaxDistanceX[0]) / 5 * 3)
            )
            {
                animator.SetFloat("monsterSpeed", moveAttackAniSpeed_Now * monsterSp);
                // 往右邊發射直到左邊貼到牆壁
                while (!Robot.instance.isTouchWall_Left)
                {
                    isMoveAttack = true;
                    Robot.instance.MoveSpeed_Now +=
                        MoveSpeed_increased * Time.deltaTime * moveAttackAniSpeed_Now;
                    transform.position = Vector3.MoveTowards(
                        transform.position,
                        new Vector3(
                            tempEnemyPos.x + enemyData.enemyMaxDistanceX[0],
                            transform.position.y,
                            0
                        ),
                        Robot.instance.MoveSpeed_Now * Time.deltaTime * monsterSp
                    );
                    RobotData.changeDirction();
                    yield return null;
                }
                isMoveAttack = false;
                cameraController.instance.shake = 0.5f;
                cameraController.instance.shakeAmount = 0.05f;
                yield return new WaitForSeconds(1 / monsterSp);
                RobotData.facePlayer();
                yield return new WaitForSeconds(1 / monsterSp);
                animator.SetFloat("monsterSpeed", monsterSp);
                yield return new WaitForSeconds(1 / monsterSp);
                RobotData.changeState(Robot.State.idle);
            }
            else
            {
                // 跑到中間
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
                yield return new WaitForSeconds(1 / monsterSp);
                animator.SetBool("move", false);
                yield return new WaitForSeconds(1 / monsterSp);
                RobotData.facePlayer();
                yield return new WaitForSeconds(1 / monsterSp);
                RobotData.changeState(Robot.State.bomb);
            }
        }
        else if (Robot.instance.isTouchWall_Left)
        {
            // player是否在機器人附近 //整個場地的3/5，是的話，進入爆炸階段
            if (
                Robot.instance.playerTrans.position.x
                > tempEnemyPos.x
                    + enemyData.enemyMaxDistanceX[1]
                    - ((enemyData.enemyMaxDistanceX[1] - enemyData.enemyMaxDistanceX[0]) / 5 * 2)
            )
            {
                animator.SetFloat("monsterSpeed", moveAttackAniSpeed_Now * monsterSp);
                // 左邊貼到牆，從左邊發射直到又邊貼到牆
                while (!Robot.instance.isTouchWall_Right)
                {
                    isMoveAttack = true;
                    Robot.instance.MoveSpeed_Now +=
                        MoveSpeed_increased * Time.deltaTime * moveAttackAniSpeed_Now;
                    transform.position = Vector3.MoveTowards(
                        transform.position,
                        new Vector3(
                            tempEnemyPos.x + enemyData.enemyMaxDistanceX[1],
                            transform.position.y,
                            0
                        ),
                        Robot.instance.MoveSpeed_Now * Time.deltaTime * monsterSp
                    );
                    RobotData.changeDirction();
                    yield return null;
                }
                isMoveAttack = false;
                cameraController.instance.shake = 0.5f;
                cameraController.instance.shakeAmount = 0.05f;
                yield return new WaitForSeconds(1 / monsterSp);
                RobotData.facePlayer();
                yield return new WaitForSeconds(1 / monsterSp);
                animator.SetFloat("monsterSpeed", monsterSp);
                yield return new WaitForSeconds(1 / monsterSp);
                RobotData.changeState(Robot.State.idle);
            }
            else
            {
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
                yield return new WaitForSeconds(1 / monsterSp);
                animator.SetBool("move", false);
                yield return new WaitForSeconds(1 / monsterSp);
                RobotData.facePlayer();
                yield return new WaitForSeconds(1 / monsterSp);
                RobotData.changeState(Robot.State.bomb);
            }
        }
    }

    // private void OnCollisionEnter2D(Collider2D other)
    // {
    //     if (isMoveAttack)
    //     {
    //         if (other.CompareTag("Player") || other.name == "PlayerHead")
    //         {
    //             playercontroll.HP -= enemyData.basicDamage * multipleDamage;
    //         }
    //     }


    // }



}
