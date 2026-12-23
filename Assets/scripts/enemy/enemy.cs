using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;
public class enemy : MonoBehaviour
{
    // enemy 管理 整個生成位置/管理巡邏點生成位置 /被打的判定/HP/物件的消滅
    [Header("目前生命")]
    public float HP;
    [Header("原始生命")]
    public float basicHP;
    [Header("地圖等級與HP間的關係")]
    public float mapLVAndBasicHP_AssociationVariable;
    [Header("基礎傷害")]
    public float basicDamage;
    [Header("地圖等級與傷害間的關係")]
    public float mapLVAndDamage_AssociationVariable;
    [Header("怪物整體速度")]
    public float monsterSpeed;
    [Header("地圖等級與怪物速度間的關係")]
    public float mapLVAndSp_AssociationVariable;

    [Header("生成的空節點(巡邏用)")]
    public GameObject emptyObj;

    [Header("搜索敵人範圍，(發現)")]
    public float checkPlayerRadius;
    [Header("搜索敵人範圍，(攻擊)")]
    public float checkPlayerRadius_Attack;

    [Header("在哪個layer是人物")]
    public LayerMask checkPlayer;

    [Header("最大/最小巡邏點數量")]
    public int patrolMin, patrolMax;
    [Header("巡邏點")]
    public List<GameObject> patrolPoint; //GameObject 17/9

    [Header("房間距離，找巡邏點用")]
    public List<float> enemyMaxDistanceX, enemyMaxDistanceY;
    [Header("要生成的寶箱")]
    public GameObject chest;
    [Header("得寶機率,與地圖等級相乘")]
    [Range(0f, 1f)]
    public float getChestChance;
    [Header("判斷enemy是否快要碰到牆")]
    // public float wallPlayerDistance; // 牆壁與enemy需要幾倍的player距離
    public enemyTouchWall enemyTouchWall;
    public LayerMask layer_wall; //牆壁的layer
    [Header("判斷附近有其他enemy")]    // public float EnemyToEnemyDis; // enemy與enemy之間需要幾倍的player距離
    public checkEnemyNear checkEnemyNear;
    public LayerMask layer_enemy; //怪物的layer
    [Header("傳送門")]
    public GameObject portalObj;

    //以下都不用動
    [Header("由main傳來的方向")]
    public float dir;
    // 
    [Header("與目前位置最接近的節點")]
    public GameObject lowestClosePos;
    // 
    [Header("Gizmos計算(debug用)")]
    public Transform ballTransform;
    public float ballRadius; //0.24剛好
    // 
    [Header("若player閃打，被打的怪物不准移動")]
    public bool playerFlashAttacking;
    // 
    GameObject mainEnemy; //主要在移動的敵人物件
    // 
    void Start()
    {
        mainEnemy = transform.Find("main").gameObject;
        basicHP = basicHP * (1 + (((float)GameManager.instance.MapLV) * mapLVAndBasicHP_AssociationVariable / 100));
        HP = basicHP;
        basicDamage = basicDamage * (1 + (((float)GameManager.instance.MapLV) * mapLVAndDamage_AssociationVariable / 100));
        monsterSpeed = monsterSpeed * (1 + (((float)GameManager.instance.MapLV) * mapLVAndSp_AssociationVariable / 100));


        // 角色初始位置與第一個巡邏點相同
        // 隨機生成巡邏點
        int patrolNum = UnityEngine.Random.Range(patrolMin, patrolMax + 1); //Range不包含最大值

        for (int i = 0; i < patrolNum; i++)
        {
            Vector3 tempEnemyPos = transform.parent.Find("RoomArea").position;
            tempEnemyPos.x += UnityEngine.Random.Range(enemyMaxDistanceX[0], enemyMaxDistanceX[1]);
            tempEnemyPos.y += UnityEngine.Random.Range(enemyMaxDistanceY[0], enemyMaxDistanceY[1]);

            GameObject temp = Instantiate(emptyObj, tempEnemyPos, Quaternion.identity);
            temp.transform.SetParent(transform);
            // temp.transform.localPosition = Vector3.zero;
            temp.name = "patrol" + i.ToString();
            patrolPoint.Add(temp);
        }
        // 巡邏點要放正確位置
        // 1.巡邏點上不能超出房間


        // layer = LayerMask.NameToLayer("wall");
        layer_wall = LayerMask.GetMask("wall");
        layer_enemy = LayerMask.GetMask("enemy");
        //      layer_wall = LayerMask.NameToLayer("wall");
        // layer_enemy = LayerMask.NameToLayer("enemy");
    }

    void Update()
    {
        // if (HP <= 0)
        // {
        //     Destroy(gameObject);
        // }
        // checkPlayerInDistance();
    }
    // private void OnDisable()
    // {
    //     // getChestChance
    //     // 可以與自身 打寶機率結合
    //     if (UnityEngine.Random.Range(0, 1.0f) <= getChestChance)
    //     {
    //         GameObject tempChest = Instantiate(chest, transform.Find("main").position, Quaternion.identity);  
    //         tempChest.transform.SetParent(cameraController.instance.target.transform);  
    //         // tempChest.GetComponent<chest>().dropRoomPos = cameraController.instance.target.gameObject;
    //     }


    // }
    public void getChest(bool isBoss = false, Action act = null)
    {
        if (isBoss || (UnityEngine.Random.Range(0, 1.0f) <= getChestChance * GameManager.instance.MapLV))
        {
            GameObject tempChest = Instantiate(chest, transform.Find("main").position, Quaternion.identity);

            // boss必掉寶箱，必噴傳送門
            if (isBoss)
            {
                tempChest.GetComponent<instantiateEquip>().isLucky = true;

                GameObject portal = Instantiate(portalObj, transform.Find("main").position, Quaternion.identity);
                portal.transform.SetParent(cameraController.instance.target.transform);
                // enemyTouchWall
                // wallTouch_Top,
                //         wallTouch_Right,
                //         wallTouch_Bottom,
                //         wallTouch_Left;
            }

            tempChest.transform.SetParent(cameraController.instance.target.transform);//在該房間內生成\
            if (act != null)
            {
                act();
            }
        }

    }
    // 碰到
    // private void OnTriggerEnter2D(Collider2D other)
    // {
    //     // Debug.Log(other.name);
    //     if (other.CompareTag("playerWeapon"))
    //     {
    //         // 被武器揮到，扣生命
    //         HP -= GameObject.Find("Player").GetComponent<playerController>().attackDamage;
    //     }
    // }

    // 範圍內是否有player,給mainEnemy用
    public bool checkPlayerInDistance()
    {
        return Physics2D.OverlapCircle(
            mainEnemy.transform.position,
            checkPlayerRadius,
            checkPlayer
        );
    }
    // 攻擊範圍
    public bool checkPlayerInDistance_Attack()
    {
        return Physics2D.OverlapCircle(
            mainEnemy.transform.position,
            checkPlayerRadius_Attack,
            checkPlayer
        );
    }



    // 挑一個與目標節點最相近的巡邏點
    public void lowestClosePatrolPoint(Vector3 originalPos)
    {
        if (lowestClosePos == null)
        {
            lowestClosePos = patrolPoint[0];
        }
        for (int i = 0; i < patrolPoint.Count; i++)
        {
            if (
                (originalPos - lowestClosePos.transform.position).magnitude
                > (originalPos - patrolPoint[i].transform.position).magnitude
            )
            {
                lowestClosePos = patrolPoint[i];
            }
        }
    }

    // movement.magnitude
    // Vector3.sqrMagnitude //返回该向量的平方长度
    // 判斷是否碰到牆壁,用於main的怪物
    public void checkWallTouch()
    {
        for (int i = 0; i < 8; i++)
        {
            Transform main = transform.Find("main/playerPos" + i.ToString());
            Vector3 playerOffset = (Vector3)GameObject
                .Find("Player")
                .GetComponent<BoxCollider2D>().offset;

            bool t = Physics2D.OverlapCircle(main.position + playerOffset, ballRadius, layer_wall);
            switch (i)
            {
                case 0:
                    enemyTouchWall.wallTouch_Top = t;
                    break;
                case 2:
                    enemyTouchWall.wallTouch_Right = t;
                    break;
                case 4:
                    enemyTouchWall.wallTouch_Bottom = t;
                    break;
                case 6:
                    enemyTouchWall.wallTouch_Left = t;
                    break;
            }
        }

    }

    public void checkEnemyTouch()
    {
        for (int i = 0; i < 8; i++)
        {
            Transform main = transform.Find("main/playerPos" + i.ToString());
            Vector3 playerOffset = (Vector3)GameObject
                .Find("Player")
                .GetComponent<BoxCollider2D>().offset;

            bool t = Physics2D.OverlapCircle(main.position + playerOffset, ballRadius, layer_enemy);
            switch (i)
            {
                case 0:
                    checkEnemyNear.enemy_Top = t;
                    break;
                case 1:
                    checkEnemyNear.enemy_TopRight = t;
                    break;
                case 2:
                    checkEnemyNear.enemy_Right = t;
                    break;
                case 3:
                    checkEnemyNear.enemy_BottomRight = t;
                    break;
                case 4:
                    checkEnemyNear.enemy_Bottom = t;
                    break;
                case 5:
                    checkEnemyNear.enemy_BottomLeft = t;
                    break;
                case 6:
                    checkEnemyNear.enemy_Left = t;
                    break;
                case 7:
                    checkEnemyNear.enemy_TopLeft = t;
                    break;
            }
        }

    }

    // private void OnDrawGizmos()
    // {
    //     Gizmos.color = Color.yellow;
    //     Gizmos.DrawSphere(
    //         ballTransform.position
    //             + (Vector3)GameObject.Find("Player").GetComponent<BoxCollider2D>().offset,
    //         checkPlayerRadius
    //     );
    // }



}


[System.Serializable]
public class checkEnemyNear
{
    public bool enemy_Top,
         enemy_TopRight,
         enemy_Right,
         enemy_BottomRight,
         enemy_Bottom,
         enemy_BottomLeft,
         enemy_Left,
         enemy_TopLeft;
}
[System.Serializable]
public class enemyTouchWall
{
    public bool wallTouch_Top,
        wallTouch_Right,
        wallTouch_Bottom,
        wallTouch_Left;
}