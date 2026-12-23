using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Robot : MonoBehaviour
{
    public static Robot instance;

    public enum State
    {
        idle,
        moveAway,
        moveAttack,
        bodyGunAttack,
        handGunAttack,
        Impulse,
        recover,
        bomb,
        summon,
        death
    }

    [Header("目前狀態")]
    public State action = State.idle;
    Coroutine coroutine;

    Coroutine coroutineMain;
    GameObject player;
    public Transform playerTrans;
    Animator animator;
    AnimatorStateInfo animatorInfo;

    public LayerMask playerLair;
    public LayerMask wallLair;

    // float waitTimeCount;
    public BoxCollider2D colliders;
    float lastTransX; //前一甄transform.position.x

    // --------------------------------------------------------------
    bool isTouchWall; //有無碰到牆壁(OverlapBox)-略

    [Header("多少位移判定碰牆(OverlapBox)-略")]
    public Vector2 checkWallBoxOffset;

    [Header("多少寬高判定碰牆(OverlapBox)-略")]
    public Vector2 checkWallBoxSize;

    // ---------------------------------------------------------
    public bool isTouchWall_Top,
        isTouchWall_Right,
        isTouchWall_Bottm,
        isTouchWall_Left;

    [Header("多少距離碰到牆壁")]
    public float checkWallDistance;

    [Header("可以用幾次恢復")]
    public int recoverTime;

    [Header("爆炸CD")]
    public float bombCD;
    float bombCD_now;

    //
    [Header("移動基礎速度")]
    public float MoveSpeed_Basic;

    [Header("現在移動速度")]
    public float MoveSpeed_Now;

    [Header("移動遞增速度倍率")]
    public float MoveSpeed_increased;


    [Header("機器人面對方向，1是朝向右邊，-1是朝向左邊")]
    public float RobotFaceDir;
    [Header("機器人動畫tornado狀態")]
    public int tornadoStatus; //1是結束

    enemy enemyData;

    // 怪物整體速度
    float monsterSp;
    float HP; //目前生命
    float basicHP; //基礎生命
    public Vector3 tempEnemyPos;

    void Start() { }

    private void OnEnable()
    {
        instance = this;
        player = GameObject.Find("Player");
        playerTrans = GameObject.Find("Player").transform;  

        animator = transform.Find("PIC").GetComponent<Animator>();
        animatorInfo = animator.GetCurrentAnimatorStateInfo(0); //目前狀態資訊
        colliders = transform.Find("PIC").GetComponent<BoxCollider2D>();
        enemyData = GetComponentInParent<enemy>();
        monsterSp = enemyData.monsterSpeed;
        basicHP = enemyData.basicHP;
        tempEnemyPos = transform.parent.parent.Find("RoomArea").position;
        coroutineMain = StartCoroutine(switchActionStatus());
        animator.SetFloat("monsterSpeed", enemyData.monsterSpeed);

        // HP = GetComponentInParent<enemy>().HP;

    }

    // Update is called once per frame
    void Update()
    {
        // 收命低於0
        if (enemyData.HP <= 0)
        {
            //    
            if (action != State.death)
            {
                // StopAllCoroutines();
                StopCoroutine(coroutine);
                StopCoroutine(coroutineMain);
                changeState(State.death);
            }

        }
        checkTouchWall(); //是否碰到牆壁
        refreshCD();
    }

    IEnumerator switchActionStatus()
    {  
        HP = enemyData.HP;
        switch (action)
        {
            case State.idle:
                yield return new WaitForSeconds(1 / monsterSp);
                facePlayer();
                if ((HP / basicHP < 0.5f) && (bombCD_now <= 0))
                {
                    bombCD_now = bombCD;
                    changeState(State.bomb);
                }
                else if ((HP / basicHP <= 0.3f) && (recoverTime > 0))
                {
                    // 半血及還能恢復次數>0
                    recoverTime -= 1;
                    changeState(State.recover);
                }
                else
                {
                    changeState(State.moveAway);
                }   
                break;
            case State.moveAway:
                yield return coroutine = StartCoroutine(GetComponent<moveAway>().moveAwayAction());
                break;
            case State.moveAttack:
                yield return coroutine = StartCoroutine(GetComponent<moveAttack>().moveAttackAction());
                break;
            case State.bodyGunAttack:
                yield return coroutine = StartCoroutine(GetComponent<bodyGunAttack>().bodyGunAttackAction());
                break;
            case State.handGunAttack:

                yield return coroutine = StartCoroutine(GetComponent<handGunAttack>().handGunAttackAction());

                break;
            case State.Impulse:
                yield return coroutine = StartCoroutine(GetComponent<robotImpulse>().robotImpulseAction());

                break;



            case State.recover:
                yield return coroutine = StartCoroutine(GetComponent<robotRecoverState>().recoveAct());

                break;
            case State.bomb:
                yield return coroutine = StartCoroutine(GetComponent<robotBomb>().bombAct());
                break;
            case State.summon:
                break;
            case State.death:
                animator.SetTrigger("Death");
                break;
        }
        // yield return null;
    }

    public void changeState(State state)
    {
        action = state;
        coroutineMain = StartCoroutine(switchActionStatus());
    }

    public void facePlayer()
    {
        if (transform.position.x > playerTrans.position.x)
        {
            // transform.rotation = Quaternion.Euler(0, 180, 0);
            transform.localScale = new Vector3(-1, 1, 1);
            RobotFaceDir = -1;
        }
        else
        {
            transform.localScale = new Vector3(1, 1, 1);
            RobotFaceDir = 1;
            // transform.rotation = Quaternion.Euler(0, 0, 0);
        }
    }

    public void changeDirction()
    {
        if (transform.position.x > lastTransX)
        {
            transform.localScale = new Vector3(1, 1, 1);
            RobotFaceDir = 1;
        }
        else
        {
            transform.localScale = new Vector3(-1, 1, 1);
            RobotFaceDir = -1;
        }
        lastTransX = transform.position.x;
    }



    void checkTouchWall()
    {
        // overlapBox 判斷
        // Collider2D touchWall = Physics2D.OverlapBox(
        //     (Vector2)colliders.bounds.center + checkWallBoxOffset, //colliders.bounds.center
        //     checkWallBoxSize, //colliders.bounds.size
        //     0,
        //     wallLair
        // );
        // if (touchWall)
        // {
        //     isTouchWall = true;
        // }
        // else
        // {
        //     isTouchWall = false;
        // }
        // -----------------------------

        // raycast判斷
        isTouchWall_Top = RacyacsBool(
            colliders.bounds.center,
            transform.up,
            colliders.bounds.size.y / 2 + checkWallDistance,
            wallLair
        );
        isTouchWall_Right = RacyacsBool(
            colliders.bounds.center,
            transform.right,
            colliders.bounds.size.x / 2 + checkWallDistance,
            wallLair
        );
        isTouchWall_Bottm = RacyacsBool(
            colliders.bounds.center,
            -transform.up,
            colliders.bounds.size.y / 2 + checkWallDistance,
            wallLair
        );
        isTouchWall_Left = RacyacsBool(
            colliders.bounds.center,
            -transform.right,
            colliders.bounds.size.x / 2 + checkWallDistance,
            wallLair
        );
    }

    bool RacyacsBool(Vector2 ori, Vector2 dir, float len, LayerMask lair)
    {
        RaycastHit2D temp = Physics2D.Raycast(ori, dir, len, lair);
        Debug.DrawRay((Vector3)ori, (Vector3)dir * len, Color.red, 1);
        if (temp)
        {
            return true;
        }
        else
        {
            return false;
        }
    }

    void refreshCD()
    {
        if (action != State.bomb)
        {
            if (bombCD_now < 0)
            {
                bombCD_now = 0;
            }
            else
            {
                bombCD_now -= Time.deltaTime;
            }
        }

    }

    void OnDrawGizmosSelected()
    {
        // Gizmos.color = new Color(1, 0, 0, 0.5f);
        // Gizmos.DrawCube((Vector2)colliders.bounds.center + checkWallBoxOffset, checkWallBoxSize);
    }

    void OnMouseOver()
    {
        // Debug.Log("hover");
    }

    // 被武器砍到
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.name == "playerWeapon")
        {
            Debug.Log(other.gameObject.name);
        }
         Debug.Log(other.gameObject.name);
    }

    private void OnCollisionEnter2D(Collision2D other)
    {
        if (other.gameObject.name == "Player") { 
             Debug.Log(other.gameObject.name);
        }
         Debug.Log(other.gameObject.name);
    }
}
