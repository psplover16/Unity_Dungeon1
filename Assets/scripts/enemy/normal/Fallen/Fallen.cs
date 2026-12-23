using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Fallen : MonoBehaviour
{
    [Header("移動速度")]
    public float movespeed;

    public float runspeed;

    bool insameRoom;
    Vector2 lastPos;
    public Animator anim;

    // bool death; //死亡自爆發動
    bool withPlayerTouch; //與player接觸
    bool PatrolStatus; //巡邏狀態
    int PatrolNow; //目前在第個巡邏點
    public bool isBumb; //爆炸ING? 有爆炸，則不能再爆炸

    [Header("爆炸膨脹倍率")]
    public float bombRadiusEnlarge;

    [Header("爆炸前膨脹時間")]
    public float beforeBombTime;

    //    目前物件大小
    float objScale_now;
    float monsterSp;

    // 1.警戒範圍內沒人:在巡邏點來回移動
    // 2.警戒特定範圍內有人且與PLAYER在相同房間
    // 追人，=>靠近player，接觸=>自爆
    // 脫離房間/停止，找尋最近巡邏點，開始巡邏

    void Start()
    {
        // anim = GetComponent<Animator>();
        anim = transform.Find("PIC").GetComponent<Animator>();
        lastPos = new Vector2(0, 0);
        objScale_now = 1;
        monsterSp = GetComponentInParent<enemy>().monsterSpeed;
        // 爆炸
        anim.SetFloat("deathSp", monsterSp);
    }

    // Update is called once per frame
    void Update()
    {
        //判斷是否與player相同房間
        insameRoom = transform.GetComponentInParent<room>().inThisRoom;
        Vector3 playerPos = GameObject.Find("Player").transform.position;

        if (GetComponentInParent<enemy>().HP <= 0)
        {            
            GetComponentInParent<enemy>().getChest();
            Destroy(transform.parent.gameObject);
        }

        // 接觸到player，怪物膨脹，膨脹完自爆
        if (withPlayerTouch)
        {
            death(); //怪物膨脹，膨脹完自爆

            return;
        }

        // 房間內且在警戒範圍內有player，追player
        if (insameRoom && GetComponentInParent<enemy>().checkPlayerInDistance())
        {
            PatrolStatus = false;
            // 若player與enemy接觸，enemy自爆，沒有則繼續追
            move(playerPos, runspeed);
        }
        else
        { //去最近的巡邏點
            // 是巡邏狀態,依節點順序巡邏
            if (PatrolStatus)
            {
                move(
                    GetComponentInParent<enemy>().patrolPoint[PatrolNow].transform.position,
                    movespeed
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
                move(GetComponentInParent<enemy>().lowestClosePos.transform.position, movespeed);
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
        }
        checkDirction();
        GetComponentInParent<enemy>().checkWallTouch();
        GetComponentInParent<enemy>().checkEnemyTouch();
    }

    void move(Vector3 targetPos, float speed)
    {
        if (GetComponentInParent<enemy>().playerFlashAttacking)
        {
            return;
        }
        transform.position = Vector3.MoveTowards(
            transform.position,
            targetPos,
            speed * Time.deltaTime * monsterSp
        );
    }

    // 判斷方向
    void checkDirction()
    {
        // 判斷方向，上一幀位置與目前幀位置差異決定方向
        if (transform.position.x - lastPos.x > 0)
        {
            if (transform.position.y - lastPos.y > 0)
            {
                anim.SetInteger("dir", 1);
                GetComponentInParent<enemy>().dir = 1;
            }
            else if (transform.position.y - lastPos.y < 0)
            {
                anim.SetInteger("dir", 3);
                GetComponentInParent<enemy>().dir = 3;
            }
            else
            {
                anim.SetInteger("dir", 2);
                GetComponentInParent<enemy>().dir = 2;
            }
        }
        else if (transform.position.x - lastPos.x < 0)
        {
            if (transform.position.y - lastPos.y > 0)
            {
                anim.SetInteger("dir", 7);
                GetComponentInParent<enemy>().dir = 7;
            }
            else if (transform.position.y - lastPos.y < 0)
            {
                anim.SetInteger("dir", 5);
                GetComponentInParent<enemy>().dir = 5;
            }
            else
            {
                anim.SetInteger("dir", 6);
                GetComponentInParent<enemy>().dir = 6;
            }
        }
        else
        {
            if (transform.position.y - lastPos.y > 0)
            {
                anim.SetInteger("dir", 0);
                GetComponentInParent<enemy>().dir = 0;
            }
            else if (transform.position.y - lastPos.y < 0)
            {
                anim.SetInteger("dir", 4);
                GetComponentInParent<enemy>().dir = 4;
            }
        }
        lastPos = (Vector2)transform.position;
    }

    void death()
    {
        //怪物膨脹，膨脹完自爆
        if (objScale_now < bombRadiusEnlarge)
        {
            objScale_now += ((bombRadiusEnlarge - 1) * Time.deltaTime * monsterSp) / beforeBombTime;
        }
        else if (objScale_now >= bombRadiusEnlarge)
        {
            objScale_now = bombRadiusEnlarge;
            anim.SetBool("death", true);
        }
        transform.localScale = new Vector3(objScale_now, objScale_now, 1);
    }

    // 碰到玩家，觸發死亡爆炸
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            withPlayerTouch = true; //接觸到player
        }
        // if (other.CompareTag("playerWeapon"))
        // {
        //     // 被武器揮到
        //     Destroy(transform.parent.gameObject);
        // }
    }

    // 死亡爆炸動畫發生時，爆炸給傷害
    // private void OnTriggerStay2D(Collider2D other)
    // {
    //     if ((animatorInfo.IsName("death")))
    //     {
    //         // 只會有一次爆炸傷害
    //         if (!isBumb)
    //         {
    //             GameObject.Find("Player").GetComponent<playerController>().HP -= bombDamage;
    //             isBumb = true;
    //         }
    //     }
    // }

    // public void deathbomb()
    // {
    //     bool tempp = Physics2D.OverlapCircle(
    //         transform.position,
    //         GetComponent<BoxCollider2D>().size.x / 2,
    //         LayerMask.GetMask("Player") | LayerMask.GetMask("PlayerSneak")
    //     );

    //     if (!isBumb & tempp)
    //     {
    //         GameObject.Find("Player").GetComponent<playerController>().HP -= bombDamage;
    //         isBumb = true;
    //     }

    //     if ((animatorInfo.normalizedTime > 1.0f) && (animatorInfo.IsName("death"))) //normalizedTime: 範圍0 -- 1,  0是動作開始，1是動作結束
    //     {
    //         Destroy(transform.parent.gameObject);
    //     }
    // }
}
