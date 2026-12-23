using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RCCar : MonoBehaviour
{
    [Header("移動速度")]
    public float movespeed;

    [Header("衰減速度幾秒歸0")]
    public float moveSpeed_decrease; //幾秒歸0

    public enum State
    {
        checkStatus, //檢查狀態
        patrol,
        chasePlayer,
        Attack,
        justTurn,
        death
    }

    public enum attackState
    {
        riseGun,
        Attacking,
        closeGun,
    }

    [Header("目前狀態")]
    public State action = State.checkStatus;
    public attackState attackStateNow = attackState.riseGun;
    public float movespeed_now;
    bool anim_turnning;
    public bool insameRoom;

    // Vector2 lastPos;
    public Animator anim;
    Vector3 playerPos;
    GameObject playerObj;

    // GameObject gunLight;
    bool PatrolStatus; //巡邏狀態
    int PatrolNow; //目前在第個巡邏點

    // bool attackingAnim;
    AnimatorStateInfo animatorInfo => anim.GetCurrentAnimatorStateInfo(0);
    Transform PIC;
    float monsterSp; //速度越快，移動越快，衰退越快

    void Start()
    {
        anim = transform.Find("PIC").GetComponent<Animator>();
        monsterSp = GetComponentInParent<enemy>().monsterSpeed;
        // lastPos = new Vector2(0, 0);
        playerObj = GameObject.Find("Player");
        movespeed = movespeed * monsterSp;
        anim.SetFloat("monsterSp", monsterSp);
        movespeed_now = movespeed;

        PIC = transform.Find("PIC");
        // gunLight = transform.Find("gunLight").gameObject;

    }

    void Update()
    {
        //判斷是否與player相同房間
        insameRoom = transform.GetComponentInParent<room>().inThisRoom;
        playerPos = GameObject.Find("Player").transform.position;
        checkStatus();
        switch (action)
        {
            case State.checkStatus:

                break;
            case State.justTurn:
                // 速度會慢慢減少，當速度小於等於0時，播放動畫補充速度
                anim.SetBool("turn", true);
                break;
            case State.patrol:
                patrolAct();
                break;
            case State.chasePlayer:
                PatrolStatus = false;

                move(playerPos, movespeed_now);
                speedCountDown();
                break;
            case State.Attack:
                PatrolStatus = false;
                // anim.SetBool("attackStart", true);

                switch (attackStateNow)
                {
                    case attackState.riseGun:

                        anim.SetBool("attackStart", true);
                        break;
                    case attackState.Attacking:
                        anim.SetBool("attackStart", true);
                        anim.SetBool("attackIng", true);
                        break;
                    case attackState.closeGun:

                        // anim.SetBool("attackStart", true);
                        anim.SetBool("attackIng", false);
                        break;
                }
                break;

            case State.death:
                anim.SetBool("turn", false);
                anim.SetTrigger("death");
                break;
        }

        checkDirction();
        GetComponentInParent<enemy>().checkWallTouch();
        GetComponentInParent<enemy>().checkEnemyTouch();
    }

    //    checkStatus, //檢查狀態
    //     patrol,
    //     riseGun,
    //     Attacking,
    //     closeGun,

    //     justTurn,
    //     death


    void checkStatus()
    {
        // 優先度:死亡>攻擊狀態>速度清0重製>追擊>巡邏

        if (GetComponentInParent<enemy>().HP <= 0)
        {
            action = State.death;
            return;
        }
        else if (insameRoom && GetComponentInParent<enemy>().checkPlayerInDistance_Attack())
        {
            action = State.Attack;
            movespeed_now = 0;
        }
        else if (movespeed_now <= 0 && action != State.Attack)
        {
            action = State.justTurn;
        }
        else if (insameRoom && GetComponentInParent<enemy>().checkPlayerInDistance())
        {
            action = State.chasePlayer;
        }
        else
        {
            if (attackStateNow != attackState.riseGun)
            {
                return;
            }
            // anim.SetBool("attackStart", false);
            // anim.SetBool("attackIng", false);
            action = State.patrol;
        }
    }

    //
    void speedCountDown()
    {
        movespeed_now -= movespeed * monsterSp / moveSpeed_decrease * Time.deltaTime;
        if (movespeed_now <= 0)
        {
            movespeed_now = 0;
        }
    }

    void patrolAct()
    {
        //去最近的巡邏點
        // 是巡邏狀態,依節點順序巡邏

        if (PatrolStatus)
        {
            move(
                GetComponentInParent<enemy>().patrolPoint[PatrolNow].transform.position,
                movespeed_now
            );
            if (
                transform.position
                == GetComponentInParent<enemy>().patrolPoint[PatrolNow].transform.position
            )
            {
                // 若該節點是最後一個節點，則下一個巡邏點要第一個節點
                if (PatrolNow == GetComponentInParent<enemy>().patrolPoint.Count - 1)
                {
                    PatrolNow = 0;
                }
                else
                {
                    // 下一個節點
                    PatrolNow++;
                }
            }
        }
        else
        {
            // 非巡邏狀態，找最近的節點，走過去
            // 挑一個與目標節點最相近的巡邏點
            GetComponentInParent<enemy>()
                .lowestClosePatrolPoint(transform.position);
            // 移動到最近節點的位置
            move(GetComponentInParent<enemy>().lowestClosePos.transform.position, movespeed_now);
            // 碰到巡邏點，開啟巡邏狀態
            if (
                transform.position
                == GetComponentInParent<enemy>().lowestClosePos.transform.position
            )
            {
                PatrolStatus = true;
                PatrolNow = GetComponentInParent<enemy>().patrolPoint.IndexOf(
                    GetComponentInParent<enemy>().lowestClosePos
                );
            }
        }

        speedCountDown();
    }

    void move(Vector3 targetPos, float speed)
    {
        if (GetComponentInParent<enemy>().playerFlashAttacking)
        {
            return;
        }
        if (LayerMask.LayerToName(playerObj.layer) == "PlayerSneak")
        {
            return;
        }
        //  移動時判斷方向
        // other.CompareTag("Player")
        if (transform.position.x - targetPos.x > 0)
        {
            PIC.rotation = Quaternion.Euler(0, 180, 0);
            // GetComponentInParent<enemy>().dir = 6;
            // gunLight.transform.localPosition = new Vector3(-0.28f, 0.7f, 0);
            // gunLight.transform.localScale = new Vector3(-1, 1, 1);
            // GetComponent<SpriteRenderer>().flipX = true;
        }
        if (transform.position.x - targetPos.x < 0)
        {
            PIC.rotation = Quaternion.Euler(0, 0, 0);
            // GetComponentInParent<enemy>().dir = 2;
            // gunLight.transform.localPosition = new Vector3(0.28f, 0.7f, 0);
            // gunLight.transform.localScale = new Vector3(1, 1, 1);
            // GetComponent<SpriteRenderer>().flipX = false;
        }
        transform.position = Vector3.MoveTowards(
            transform.position,
            targetPos,
            speed * Time.deltaTime
        );
    }

    // 判斷方向
    void checkDirction()
    {
        if (LayerMask.LayerToName(playerObj.layer) == "PlayerSneak")
        {
            return;
        }
        // 判斷方向,攻擊模式會瞄準角色
        if (action == State.Attack)
        {
            if (transform.position.x > playerPos.x)
            {
                PIC.rotation = Quaternion.Euler(0, 180, 0);
                // GetComponent<SpriteRenderer>().flipX = true;
                // gunLight.transform.localPosition = new Vector3(-0.28f, 0.7f, 0);
                // gunLight.transform.localScale = new Vector3(-1, 1, 1);
                GetComponentInParent<enemy>().dir = 6;
            }
            else if (transform.position.x < playerPos.x)
            {
                PIC.rotation = Quaternion.Euler(0, 0, 0);
                // GetComponent<SpriteRenderer>().flipX = false;
                // gunLight.transform.localPosition = new Vector3(0.28f, 0.7f, 0);
                // gunLight.transform.localScale = new Vector3(1, 1, 1);
                GetComponentInParent<enemy>().dir = 2;
            }
        }
    }

    // 以下是放在animation裡的function


    private void OnTriggerEnter2D(Collider2D other) { }
}
