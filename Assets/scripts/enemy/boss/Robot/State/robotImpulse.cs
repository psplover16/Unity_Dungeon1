using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering.Universal;
public class robotImpulse : MonoBehaviour
{
    Animator animator => transform.Find("PIC").GetComponent<Animator>();
    float monsterSp => GetComponentInParent<enemy>().monsterSpeed; //  怪物整體速度
    float MoveSpeed_Basic => GetComponent<Robot>().MoveSpeed_Basic;
    float MoveSpeed_increased => GetComponent<Robot>().MoveSpeed_increased;
    enemy enemyData => GetComponentInParent<enemy>();
    Robot RobotData => GetComponent<Robot>();
    Vector3 tempEnemyPos => GetComponent<Robot>().tempEnemyPos;
    BoxCollider2D colliders => transform.Find("PIC").GetComponent<BoxCollider2D>();

    [Header("Impulse持續時間")]
    public float ImpulseDuration;

    [Header("衝擊波初始速度")]
    public float ImpulseSpeed;

    float ImpulseDuration_Now;
    public bool Impulse; //控制是否開啟衝擊波
    public bool willToIdle; //是否要準備回idle

    [SerializeField]
    GameObject ImpulseObj;
    AnimatorStateInfo animatorInfo;

    //
    private void OnEnable()
    {

    }
    private void FixedUpdate()
    {
        if (Impulse)
        {
            ImpulseDuration_Now += Time.fixedDeltaTime;
            if (ImpulseObj.GetComponent<SpriteRenderer>().size.x >= 1)
            {
                float t = ImpulseObj.transform.localScale.x + ImpulseSpeed * monsterSp * Time.fixedDeltaTime;     
                if (ImpulseObj.transform.localScale.x < 13)
                {
                    ImpulseObj.GetComponent<Light2D>().enabled = true;
                    ImpulseObj.transform.localScale = new Vector3(t, 1, 1);
                }
                else
                {
                    ImpulseObj.GetComponent<SpriteRenderer>().size += new Vector2(
                        ImpulseSpeed * monsterSp * Time.fixedDeltaTime,
                        0
                    );
                    ImpulseObj.GetComponent<BoxCollider2D>().size += new Vector2(
                        ImpulseSpeed * monsterSp * Time.fixedDeltaTime,
                        0
                    );
                    ImpulseObj.GetComponent<BoxCollider2D>().offset = new Vector2(
                        ImpulseObj.GetComponent<SpriteRenderer>().size.x / 2,
                        ImpulseObj.GetComponent<BoxCollider2D>().offset.y
                    );
                }


            }
            else
            {
                ImpulseObj.GetComponent<SpriteRenderer>().size += new Vector2(
                    ImpulseSpeed * monsterSp * Time.fixedDeltaTime,
                    0
                );
                ImpulseObj.GetComponent<BoxCollider2D>().size += new Vector2(
                    ImpulseSpeed * monsterSp * Time.fixedDeltaTime,
                    0
                );
                ImpulseObj.GetComponent<BoxCollider2D>().offset = new Vector2(
                    ImpulseObj.GetComponent<SpriteRenderer>().size.x / 2,
                    ImpulseObj.GetComponent<BoxCollider2D>().offset.y
                );

            }

        }
        else
        {
            // 衝擊波由改變寬度改成 前進
            if (ImpulseObj.activeSelf)
            {
                // ImpulseObj.GetComponent<SpriteRenderer>().size -= new Vector2(
                //     ImpulseSpeed * Time.fixedDeltaTime,
                //     0
                // );
                // ImpulseObj.GetComponent<BoxCollider2D>().size -= new Vector2(
                //     ImpulseSpeed * Time.fixedDeltaTime,
                //     0
                // );
                // ImpulseObj.GetComponent<BoxCollider2D>().offset = new Vector2(
                //     ImpulseObj.GetComponent<SpriteRenderer>().size.x / 2,
                //     ImpulseObj.GetComponent<BoxCollider2D>().offset.y
                // );
                ImpulseObj.transform.position +=
                    new Vector3(ImpulseSpeed * monsterSp * Time.fixedDeltaTime, 0, 0)
                    * Robot.instance.RobotFaceDir;
                //
                //
            }
            else
            {
                ImpulseObj.GetComponent<SpriteRenderer>().size = new Vector2(0.01f, 1);
                ImpulseObj.GetComponent<BoxCollider2D>().size = new Vector2(0.01f, 0.925f);
                ImpulseObj.GetComponent<BoxCollider2D>().offset = new Vector2(0.005f, 0);
                ImpulseObj.transform.localPosition = new Vector3(1, 0.022f, 0);
            }
        }
    }

    public IEnumerator robotImpulseAction()
    {
        Robot.instance.MoveSpeed_Now = MoveSpeed_Basic;
        RobotData.facePlayer();
        willToIdle = false;
        ImpulseDuration_Now = 0; //持續時間重製
        animator.SetFloat("whichAction", 0);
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

                // 瞄準(上下移動)
                transform.position = Vector3.MoveTowards(
                    transform.position,
                    tempAimPosition,
                    Robot.instance.MoveSpeed_Now * Time.deltaTime * monsterSp
                );
                //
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

        // 發射衝擊波
        // 播放發射衝擊波動畫


        animator.SetBool("Impulse", true);
        // while (true) {
        //     ImpulseDuration_Now+=Time.deltaTime;
        //  }


        while (ImpulseDuration_Now <= ImpulseDuration)
        {
            // Impulse = true;

            // 慢慢跟隨player
            yield return null;
        }

        animator.SetFloat("whichAction", 2);
        // yield return new WaitForSeconds(100);
        // animatorInfo.IsName("MeleeAttack")
        while (!willToIdle)
        {
            yield return null;
        }
        yield return new WaitForSeconds(1 / monsterSp);

        animator.SetBool("Impulse", false);
        animator.SetFloat("whichAction", 0);
        RobotData.changeState(Robot.State.idle);
    }




    void OnTriggerEnter2D() { }
}
