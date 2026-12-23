using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class playerController : MonoBehaviour
{
    Rigidbody2D rb;
    Vector2 movement;
    Animator anim;

    [Header("技能資訊")]
    public skillGetStatus skill_GetStatus;
    [Header("施法")]
    public bool casting; //正在施法狀態?
    public float castSpeed;
    public spell SpellType;

    public enum spell
    {
        none,
        lightPower, //亮光
        Recover,
        Heal,
        Hard,
        DamageUP,
        AttackSpeedUP,
        MoveSpeedUP,
        Kishin
    }

    [Header("衝擊波")]
    public float weaveSpeed; //衝擊波速度
    public float weaveCD; //衝擊波基礎CD
    public float weave_reduce;//衝擊波傷害減免 //原本傷害除以多少
    float weaveCD_now; //衝擊波目前CD



    [Header("瞬移")]
    public bool flashTriggerStatus; //是否有開啟瞬移
    public float flashCD; //衝擊波基礎CD 
    float flashCD_now; //衝擊波目前CD
    public float flashSpeed; //瞬移速度


    //
    [Header("光源")]
    public float lightPowerCD; //光源基礎CD
    float lightPowerCD_now; //光源目前CD


    public float lightPowerDuration; //光源基礎持續時間
    float lightPowerDuration_now; // 光源目前持續時間

    public float lightPower_MaxIntensity; // 光源亮度
    public float lightPower_MaxRadius; // 光源照亮範圍

    [Header("隱形術")]
    public float Sneak_PrepareTime; //隱形施法時間
    float Sneak_PrepareTimeNow; //開啟隱形後開始倒數 至  Sneak_PrepareTime 就隱形
    public float SneakCD; //隱形基礎CD
    float SneakCD_now; //隱形目前CD
    public float SneakDuration; //隱形基礎持續時間
    float SneakDuration_now; // 隱形目前持續時間

    public float sneak_minAlpha; //隱身到多少透明值
    float sneak_alpha; //先隱身，隱身的alpha
    bool startToSneak; //準備要開始隱形

    [Header("閃現打擊")] //必定爆擊
    public float flashAttackCD; //閃打基礎CD
    float flashAttackCD_now; //閃打目前CD
    public float flashAttackSpeed; //閃打攻擊速度倍率>>>>基礎攻速*上倍率
    float flashAttack_MinDistance; //閃打>>暫時儲存怪物與player距離
    GameObject flashAttack_MinPosEnemy; //閃打>>暫時儲存怪物與player最短距離的物件
    bool flashAttacking;

    // 閃打及飛翔斬共用
    List<dirction> canDir = new List<dirction>(); //所有可以的方向，可用於 閃打及飛翔斬計算
    int flashAttackPlayerDir; //選出 player應該放置的位置，可用於 閃打及飛翔斬
    int playerfaceDir; //腳色面對敵人的方向，可用於 閃打及飛翔斬

    [Header("飛翔斬")] //對房間內所有敵人高速進行打擊，連續閃打
    public float flyAttackCD; //飛翔斬基礎CD
    float flyAttackCD_now; //飛翔斬目前CD

    public float flyAttackSpeed; //飛翔斬攻擊速度倍率>>>>基礎攻速*上倍率 
    public List<enemy> roomEnemyList = new List<enemy>(); //飛翔斬>>暫時儲存怪物與player最短距離的物件
    // List<Vector3> roomEnemyPosList = new List<Vector3>(); //房間內所有敵人該瞬的正確位置
    bool flyAttacking;


    // 方向
    public enum dirction
    {
        up,
        upRight,
        right,
        bottomRight,
        bottom,
        bottomLeft,
        left,
        upLeft
    }

    [Header("其他")]
    public GameObject dust;
    public dirction dir; //面相方向
    public float HP; //目前血量
    public float basicHP; //基礎血量
    public float def;//防禦--------------------------------------------------------debug可以做文章


    public bool attacking; //正在攻擊狀態?
    public bool die; //死亡
    public float movespeed; //移動速動
    public float attackspeed; //攻擊速度
    public float attackDamage; //攻擊傷害
    public float criticalChance;//爆擊機率
    public float criticalDamage;//爆擊加成
    public float attackDamage_float;//攻擊傷害浮點數_ 最小值/最大值，基礎是0.1。其他靠裝備
    public float isLucky;//幸運>>>浮點數會判斷多次，挑選最大值。基礎+裝備+技能，最多判斷三次
                         // public float IronReflexes; //霸體，受到攻擊會暫停當前動作，該數值越高越不受影響，滿級100

    //
    // [Header("技能獲得加成")]
    // public skillValueStatus skillValueStatus; //技能獲得加成

    private void Awake()
    {

    }
    void Start()
    {
        playerStatusTotalVal_Calc.instance.totalEquip_PlayerStatusVal_toPlayerController();
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
        changeStatusValue();
        sneak_alpha = 1;
        HP = basicHP;

    }

    void Update()
    {
        // HP
        LifeUIController.instance.lifeUICtrl(HP, basicHP);
        if (HP <= 0)
        {
            death();
            return;
        }

        // 監控面板 (基礎+裝備)*技能
        if (!attacking && !casting)
        {
            changeStatusValue();
        }

        // 移動
        movement.x = Input.GetAxisRaw("Horizontal");
        movement.y = Input.GetAxisRaw("Vertical");

        cast();
        startSneak(); //觸發潛行
        controllPlayerfade(); //圖片慢慢消失消失到一定程度>>>更換tag標籤
        attack(); //攻擊
        StartCoroutine(flashAttack());//閃打
        StartCoroutine(FlyAttack());//閃打

        if (!attacking && !casting)
        {
            flashTrigger(); //瞬間移動
            switchWalkAnim(); //走路動畫靜止動畫切換
        }

        refreshCD();
        refreshDuration();
    }

    private void FixedUpdate()
    {
        if (HP <= 0)
        {
            // Debug.Log("ZZZ");
            return;
        }
        //  Debug.Log("ZXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXX");
        // 正在攻擊/施法當中，不能移動
        if (!attacking && !casting)
        {
            flashAction();
            // 與transform.position 類似
            rb.MovePosition(rb.position + movement * movespeed * Time.fixedDeltaTime);
            playerChangeDirction(); //確認方向
        }
        checkAttackAniDone();
    }

    // 改變面板數值
    void changeStatusValue()
    {
        anim.SetFloat("attackspeed", attackspeed);
        anim.SetFloat("castSpeed", castSpeed);
    }

    void flashTrigger()
    {
        // 0613
        if (
            flashCD_now == 0
        && Input.GetKeyDown(skill_GetStatus.AllSkill[(int)skillGetStatus.skillType.flashStatus].hotKey)
        && skill_GetStatus.AllSkill[(int)skillGetStatus.skillType.flashStatus].getStatus
        )
        {
            flashTriggerStatus = true;
        }
    }

    void flashAction()
    { //超高速移動
        if (!flashTriggerStatus)
        {
            return;
        }
        flashCD_now = flashCD;
        movement.x = movement.x * flashSpeed;
        movement.y = movement.y * flashSpeed;

        Vector3 temp = rb.position + movement * movespeed * Time.fixedDeltaTime;
        float distance = (transform.position - temp).magnitude;
        for (int i = 0; i < flashSpeed; i++)
        {
            Vector3 shadowPos = Vector3.MoveTowards(
                transform.position,
                temp,
                distance / flashSpeed * i
            );
            playerShadowController.instance.getPlayerShadow(shadowPos, i / flashSpeed);
        }
        flashTriggerStatus = false;
    }

    // 圖案開始隱形的動畫
    void controllPlayerfade()
    {
        if (startToSneak)
        {
            sneak_alpha += (sneak_minAlpha - 1) * Time.deltaTime / Sneak_PrepareTime;
            // 0606
            Sneak_PrepareTimeNow += Time.deltaTime;
            if (Sneak_PrepareTimeNow >= Sneak_PrepareTime)
            {
                Sneak_PrepareTimeNow = Sneak_PrepareTime;
                sneak_alpha = sneak_minAlpha;
                // transform.tag = "PlayerSneak";
                gameObject.layer = LayerMask.NameToLayer("PlayerSneak");
                // 更換tag

            }
            // CompareTag("Player")
        }
        else
        {

        }
        GetComponent<SpriteRenderer>().color = new Color(1, 1, 1, sneak_alpha);
    }
    // 隱形切換
    void stopSneak()
    {
        // 0606
        Sneak_PrepareTimeNow = 0;
        sneak_alpha = 1;
        SneakDuration_now = 0;
        gameObject.layer = LayerMask.NameToLayer("Player");
        if (flyAttacking)
        {
            gameObject.layer = LayerMask.NameToLayer("PlayerSneak");//敵人無法追蹤
        }
        // tag切回
    }
    // 開啟會慢慢消逝的提示框




    IEnumerator FlyAttack()
    {
        // 按下按鍵/CD好/有獲得該技能/沒有處於攻擊狀態/沒有處於閃打狀態/沒有處於施法狀態/房間內有敵人
        if (
            // 0613           
            Input.GetKeyDown(skill_GetStatus.AllSkill[(int)skillGetStatus.skillType.flyAttackStatus].hotKey)
            && (flyAttackCD_now == 0)
            && skill_GetStatus.AllSkill[(int)skillGetStatus.skillType.flyAttackStatus].getStatus
            && !attacking
            && !casting
            && !flashAttacking
            && !flyAttacking
        )
        {
            enemy[] tempA = cameraController.instance.target.GetComponentsInChildren<enemy>();
            if (transform.Find("Point Light").gameObject.activeSelf)
            {
                GameManager.instance.controllNoticeObj("光源開啟狀態下無法潛行");
                yield break;
            }
            if (tempA.Length == 0)
            {
                GameManager.instance.controllNoticeObj("無有效位置可移動");
                yield break;
            }

            flyAttacking = true;
            // 開始隱形
            startToSneak = true;


            // 等到隱形完
            do
            {
                yield return null;
            } while (Sneak_PrepareTimeNow < Sneak_PrepareTime);

            if (casting)
            {//若有用施法動作的話，只有隱形。沒有後續的攻擊
                yield break;
            }
            dust.transform.position = transform.position;
            dust.SetActive(true);
            // 把所有敵人從ARRAY轉List
            roomEnemyList.Clear();
            for (int i = 0; i < tempA.Length; i++)
            {
                roomEnemyList.Add(tempA[i]);
            }



            transform.tag = "PlayerNoDamage"; //飛翔斬過程，player沒有與怪物有碰撞點      
            while (roomEnemyList.Count != 0)
            {
                gameObject.layer = LayerMask.NameToLayer("PlayerSneak");//敵人無法追蹤
                foreachFlyAttack();
                yield return new WaitForSeconds((1 + (8 / 16)) / attackspeed);//共15斟
            }
            // 開始算CD，隱形完並攻擊才開始算CD
            flyAttackCD_now = flyAttackCD;

            // yield return new WaitForSeconds(0.5f);
            dust.SetActive(false);
            // yield return new WaitForSeconds(1.5f);
            flyAttacking = false;
            gameObject.layer = LayerMask.NameToLayer("Player");
            transform.tag = "Player";
        }
    }

    void foreachFlyAttack()
    {
        if (roomEnemyList.Count == 0)
        {
            return;
        }
        enemy enemyCS = roomEnemyList[0];
        while (enemyCS == null)
        {

            if (roomEnemyList.Count > 0)
            {
                if (roomEnemyList[0] == null)
                {

                    roomEnemyList.RemoveAt(0);
                }

                if (roomEnemyList.Count != 0)
                {
                    enemyCS = roomEnemyList[0];
                }
                else
                {
                    return;
                }
            }


        }
        checkEnemyTouchWall(enemyCS, "flyAttack"); //把 該enemy所有靠牆壁的位置都踢除
        findEnemyBack(enemyCS);

        // 關閉隱形
        startToSneak = false;
        stopSneak();
        var tmpAttackspeed = attackspeed * (1 + flyAttackSpeed);
        if (tmpAttackspeed <= 0)
        {
            tmpAttackspeed = 0.01f;
        }
        anim.SetFloat("attackspeed", tmpAttackspeed);// 高速拔刀
        // 下一刀必定爆擊
        criticalChance = 100;


        // 在原地丟一個陰影(分身)     
        playerShadowController.instance.getPlayerShadow(transform.position, 0.2f);
        // 腳色瞬間移動到找到的位置，並面向怪物
        flashAttack_Telport_FaceDir(enemyCS.transform.gameObject);

        //給enemy判定 是否正在閃打，閃打時，被打的enemy停下移動            
        // enemyCS.transform.gameObject.GetComponent<enemy>().playerFlashAttacking = true;

        attacking = true;
        anim.SetTrigger("attack");
    }


    IEnumerator flashAttack()
    {

        // flash到敵人附近>加速拔刀>Attack
        // 按下按鍵/CD好/有獲得該技能/沒有處於攻擊狀態/沒有處於閃打狀態/沒有處於施法狀態/房間內有敵人
        if (
            // 0613

            Input.GetKeyDown(skill_GetStatus.AllSkill[(int)skillGetStatus.skillType.flashAttackStatus].hotKey)
            && (flashAttackCD_now == 0)
               && skill_GetStatus.AllSkill[(int)skillGetStatus.skillType.flashAttackStatus].getStatus
               && !attacking
            && !casting
            && !flashAttacking
            && !flyAttacking
        )
        {
            enemy[] tempA = cameraController.instance.target.GetComponentsInChildren<enemy>();
            if (transform.Find("Point Light").gameObject.activeSelf)
            {
                GameManager.instance.controllNoticeObj("光源開啟狀態下無法潛行");
                yield break;
            }
            if (tempA.Length == 0)
            {
                GameManager.instance.controllNoticeObj("無有效位置可移動");
                yield break;
            }


            // 開始隱形
            flashAttacking = true;
            startToSneak = true;

            // 等到隱形完
            do
            {
                yield return null;
            } while (Sneak_PrepareTimeNow < Sneak_PrepareTime);


            //找出房間內 距離最近的敵人距離及位置，然後以不靠牆壁及優先敵人背部的方式挑選
            if (!flashAttack_findPos())
            {
                yield break;
            }
            if (casting)
            {//若有用施法動作的話，只有隱形。沒有後續的攻擊
                yield break;
            }
            // 關閉隱形
            startToSneak = false;
            stopSneak();
            // 在原地丟一個陰影(分身)及地板產生灰塵        
            dust.transform.position = transform.position;
            dust.SetActive(true);
            playerShadowController.instance.getPlayerShadow(transform.position, 0.2f);

            // 腳色瞬間移動到找到的位置，並面向怪物
            flashAttack_Telport_FaceDir(flashAttack_MinPosEnemy);
            // 高速拔刀
            var tmpAttackspeed = attackspeed * (1 + flashAttackSpeed);
            if (tmpAttackspeed <= 0)
            {
                tmpAttackspeed = 0.01f;
            }
            anim.SetFloat("attackspeed", tmpAttackspeed);
            // 下一刀必定爆擊
            criticalChance = 100;
            //給enemy判定 是否正在閃打，閃打時，被打的enemy停下移動
            flashAttack_MinPosEnemy.GetComponent<enemy>().playerFlashAttacking = true;
            anim.SetTrigger("attack");
            // 開始算CD，隱形完並攻擊才開始算CD
            flashAttackCD_now = flashAttackCD;
            yield return new WaitForSeconds(0.5f);
            flashAttacking = false;
            dust.SetActive(false);
        }
    }


    // 放在flashAttack用
    bool flashAttack_findPos()
    {
        enemy[] temp = cameraController.instance.target.GetComponentsInChildren<enemy>();
        // 找出房間內 距離最近的敵人距離及位置
        for (int i = 0; i < temp.Length; i++)
        {
            if (i == 0)
            {
                flashAttack_MinDistance = Vector3.Distance(
                    transform.position,
                    temp[i].transform.Find("main").position
                );
                flashAttack_MinPosEnemy = temp[i].gameObject;
            }

            if (
                flashAttack_MinDistance
                > Vector3.Distance(transform.position, temp[i].transform.Find("main").position)
            )
            {
                flashAttack_MinDistance = Vector3.Distance(
                    transform.position,
                    temp[i].transform.Find("main").position
                );
                flashAttack_MinPosEnemy = temp[i].gameObject;
            }
        }

        // 敵人靠近牆壁的狀態?(是否有靠近哪面牆)
        enemy enemyCS = flashAttack_MinPosEnemy.GetComponent<enemy>();
        checkEnemyTouchWall(enemyCS, "flashAttack"); //把 該enemy所有靠牆壁的位置都踢除
        // canDir.Clear(); //Debug用
        // 敵人位置附近沒有落腳點，不飛
        if (canDir.Count == 0)
        {
            //      
            GameManager.instance.controllNoticeObj("無有效位置可移動");
            return false;
        }
        findEnemyBack(enemyCS);


        return true;
    }

    void findEnemyBack(enemy enemyCS)
    {
        // 找出敵人的背部
        for (int i = 0; i < 8; i++)
        {
            if (Mathf.Abs(enemyCS.dir - i) == 4)
            {
                flashAttackPlayerDir = i;
            }
        }
        // 檢查背部是否在可用方向內，若沒再可用方向 隨機從可用方向內，挑一個
        if (!canDir.Contains((dirction)flashAttackPlayerDir))
        {
            do
            {
                flashAttackPlayerDir = (int)canDir[Random.Range(0, canDir.Count)];
            } while (flashAttackPlayerDir == enemyCS.dir);
        }
    }
    void checkEnemyTouchWall(enemy enemyCS, string whichAttack)
    {
        // enemy enemyCS = flashAttack_MinPosEnemy.GetComponent<enemy>();
        // 所有可以的方向
        canDir.Clear();
        for (int i = 0; i < 8; i++)
        {
            canDir.Add((dirction)i);
        }
        // 只要有貼牆，就把不該出現的砍掉
        if (enemyCS.enemyTouchWall.wallTouch_Top)
        {
            canDir.Remove(dirction.upLeft);
            canDir.Remove(dirction.up);
            canDir.Remove(dirction.upRight);
        }
        if (enemyCS.enemyTouchWall.wallTouch_Right)
        {
            canDir.Remove(dirction.upRight);
            canDir.Remove(dirction.right);
            canDir.Remove(dirction.bottomRight);
        }
        if (enemyCS.enemyTouchWall.wallTouch_Bottom)
        {
            canDir.Remove(dirction.bottomRight);
            canDir.Remove(dirction.bottom);
            canDir.Remove(dirction.bottomLeft);
        }
        if (enemyCS.enemyTouchWall.wallTouch_Left)
        {
            canDir.Remove(dirction.bottomLeft);
            canDir.Remove(dirction.left);
            canDir.Remove(dirction.upLeft);
        }

        if (whichAttack == "flyAttack")
        {
            return;
        }
        // 附近有敵人也不要
        if (enemyCS.checkEnemyNear.enemy_Top)
        {
            canDir.Remove(dirction.up);
        }
        if (enemyCS.checkEnemyNear.enemy_TopRight)
        {
            canDir.Remove(dirction.upRight);
        }
        if (enemyCS.checkEnemyNear.enemy_Right)
        {
            canDir.Remove(dirction.right);
        }
        if (enemyCS.checkEnemyNear.enemy_BottomRight)
        {
            canDir.Remove(dirction.bottomRight);
        }
        if (enemyCS.checkEnemyNear.enemy_Bottom)
        {
            canDir.Remove(dirction.bottom);
        }
        if (enemyCS.checkEnemyNear.enemy_BottomLeft)
        {
            canDir.Remove(dirction.bottomLeft);
        }
        if (enemyCS.checkEnemyNear.enemy_Left)
        {
            canDir.Remove(dirction.left);
        }
        if (enemyCS.checkEnemyNear.enemy_TopLeft)
        {
            canDir.Remove(dirction.upLeft);
        }
    }




    void flashAttack_Telport_FaceDir(GameObject MinPosEnemy)
    {
        // 腳色瞬間移動，移動到上面找出的位置
        GameObject enemyPos = MinPosEnemy.transform.Find("main").gameObject;
        transform.position =
            enemyPos.transform.Find("playerPos" + (flashAttackPlayerDir.ToString())).position;
        // 找出player面相位置
        for (int i = 0; i < 8; i++)
        {
            if (Mathf.Abs(flashAttackPlayerDir - i) == 4)
            {
                playerfaceDir = i;
            }
        }
        // 腳色面相正確位置
        anim.SetFloat("dirction", playerfaceDir);
        attacking = true;//暫時讓攻擊速度不被update裡的 changeStatusValue影響     

    }


    void switchWalkAnim()
    {
        anim.SetFloat("speed", movement.magnitude); //magnitude  返回该向量的长度
    }

    void playerChangeDirction()
    {
        // Input.GetButton("Horizontal") || Input.GetButton("Vertical")
        if (Input.GetButton("Horizontal") || Input.GetButton("Vertical"))
        {
            if (movement.x == 0)
            {
                if (movement.y > 0)
                    dir = dirction.up;
                else if (movement.y < 0)
                    dir = dirction.bottom;
            }
            else if (movement.x > 0)
            {
                if (movement.y == 0)
                    dir = dirction.right;
                else if (movement.y > 0)
                    dir = dirction.upRight;
                else if (movement.y < 0)
                    dir = dirction.bottomRight;
            }
            else if (movement.x < 0)
            {
                if (movement.y == 0)
                    dir = dirction.left;
                else if (movement.y > 0)
                    dir = dirction.upLeft;
                else if (movement.y < 0)
                    dir = dirction.bottomLeft;
            }
            anim.SetFloat("dirction", (float)dir);
        }
    }

    void checkAttackAniDone()
    {
        // attacking中但，動畫不是attacking>>>觸發攻擊結束>>>>>>>>>>Debug用
        AnimatorStateInfo animatorInfo;
        // (animatorInfo.normalizedTime > 1.0f)
        animatorInfo = anim.GetCurrentAnimatorStateInfo(0); //目前狀態資訊
        if (attacking && (!animatorInfo.IsName("MeleeAttack")))
        {
            attacking = false;
        }
        // if (attacking && (animatorInfo.IsName("MeleeAttack")) && (animatorInfo.normalizedTime >= 5 / 23) && (animatorInfo.normalizedTime < 10 / 23))
        // {
        //     transform.Find("playerWeapon").gameObject.SetActive(true);
        // }
        // if (attacking && (animatorInfo.IsName("MeleeAttack")) && (animatorInfo.normalizedTime >= 10 / 23))
        // {
        //     transform.Find("playerWeapon").gameObject.SetActive(false);
        // }
        // if (attacking && (animatorInfo.IsName("MeleeAttack")) && (animatorInfo.normalizedTime < 5 / 23))
        // {
        //     transform.Find("playerWeapon").gameObject.SetActive(false);
        // }
    }
    void attack()
    {
        // Debug.Log(casting+"I");
        // Debug.Log(attacking+"A");
        // Debug.Log(flashAttacking+"C");
        // Debug.Log(flyAttacking+"D");

        if (Input.GetButtonDown("Attack") && !casting && !attacking && !flashAttacking
            && !flyAttacking)
        {
            if (attacking)
            {
                return;
            }
            else
            {
                attacking = true;
                startToSneak = false;
                stopSneak();
                anim.SetTrigger("attack");

                // 衝擊波CD好，且有強化過斬擊      
                if (
                    // 0613
                    weaveCD_now == 0
                && Input.GetKey(skill_GetStatus.AllSkill[(int)skillGetStatus.skillType.swordWeaveStatus].hotKey)
                && skill_GetStatus.AllSkill[(int)skillGetStatus.skillType.swordWeaveStatus].getStatus
                )
                {
                    swordWeaveController.instance.getOldWeave();
                    weaveCD_now = weaveCD;
                }
            }
        }
    }

    // 放在playerAttack的動畫最後一節點
    public void checkAttackFinish()
    {
        anim.SetTrigger("attackFinish");
        attacking = false;
        if (flashAttack_MinPosEnemy)
        {
            flashAttack_MinPosEnemy.GetComponent<enemy>().playerFlashAttacking = false;
        }

        // anim.SetBool("attackFinish", true);
    }

    void cast()
    {
        if (casting || attacking || flashAttacking || flyAttacking)
        {
            return;
        }
        openLightPower(); //施法動畫>>動畫結束>>開啟光源        
    }

    public void castFinish()
    {
        switch (SpellType)
        {
            case spell.lightPower:
                transform.Find("Point Light").gameObject.SetActive(true);
                // !transform.Find("Point Light").gameObject.activeSelf
                startToSneak = false;
                stopSneak();
                lightPowerCD_now = lightPowerCD;
                lightPowerDuration_now = lightPowerDuration;
                break;
        }

        casting = false;
        anim.SetTrigger("rangedAttackFinish");
    }

    // 觸發潛行
    void startSneak()
    {
        if (
            // 0613
            (SneakCD_now == 0)
                          // && Input.GetKeyDown(skill_GetStatus.sneakStatus.hotKey)
                          // && skill_GetStatus.sneakStatus.getStatus
                          && Input.GetKey(skill_GetStatus.AllSkill[(int)skillGetStatus.skillType.sneakStatus].hotKey)
                && skill_GetStatus.AllSkill[(int)skillGetStatus.skillType.sneakStatus].getStatus
            && !flashAttacking
            && !flyAttacking
        )
        {
            if (transform.Find("Point Light").gameObject.activeSelf)
            {

                GameManager.instance.controllNoticeObj("光源開啟狀態下無法潛行");
                return;
            }
            else
            {
                SneakCD_now = SneakCD;
                SneakDuration_now = SneakDuration;
                startToSneak = true;
            }
        }
    }

    void openLightPower()
    {
        // 0613
        if (
            (lightPowerCD_now == 0)
               && Input.GetKey(skill_GetStatus.AllSkill[(int)skillGetStatus.skillType.lightPowerStatus].hotKey)
                && skill_GetStatus.AllSkill[(int)skillGetStatus.skillType.lightPowerStatus].getStatus

        )
        {
            casting = true;
            SpellType = spell.lightPower;
            anim.SetTrigger("rangedAttack");
        }
        if (!skill_GetStatus.AllSkill[(int)skillGetStatus.skillType.lightPowerStatus].getStatus)
        {
            transform.Find("Point Light").gameObject.SetActive(false);
        }
    }

    void death()
    {
        if (die)
        {
            // AnimatorStateInfo animatorInfo;
            // animatorInfo = anim.GetCurrentAnimatorStateInfo(0); //目前狀態資訊
            // if ((animatorInfo.normalizedTime > 1.0f) && (animatorInfo.IsName("Death"))) //normalizedTime: 範圍0 -- 1,  0是動作開始，1是動作結束
            // {

            //     TransitionManager.instance.transition("dungeon", "city");
            // }
            return;
        }
        else
        {
            die = true;
        }
        // 死亡，把背包物品清空
        GameManager.instance.inventory_Bag.itemList.Clear();

        // 儲存
        // 
        anim.SetTrigger("Death");
        return;
    }
    public void changeSceneToCity()
    {
        GameController.instance.toCityScene();
        GameManager.instance.MapLV = GameManager.instance.playerBasic_Status.MapLV_Last;
        TransitionManager.instance.transition("dungeon", "city");
    }
    void refreshCD()
    {
        // 光源
        if (lightPowerCD_now > 0)
        {
            lightPowerCD_now -= Time.deltaTime;
        }
        else if (lightPowerCD_now < 0)
        {
            lightPowerCD_now = 0;
        }



        // 瞬移
        if (flashCD_now > 0)
        {
            flashCD_now -= Time.deltaTime;
        }
        else if (flashCD_now < 0)
        {
            flashCD_now = 0;
        }

        // 衝擊波
        if (weaveCD_now > 0)
        {
            weaveCD_now -= Time.deltaTime;
        }
        else if (weaveCD_now < 0)
        {
            weaveCD_now = 0;
        }

        // 閃打
        if (flashAttackCD_now > 0)
        {
            flashAttackCD_now -= Time.deltaTime;
        }
        else if (flashAttackCD_now < 0)
        {
            flashAttackCD_now = 0;
        }

        // 隱形術
        if (SneakCD_now > 0)
        {
            SneakCD_now -= Time.deltaTime;
        }
        else if (SneakCD_now < 0)
        {
            SneakCD_now = 0;
        }

        // 飛翔斬
        if (flyAttackCD_now > 0)
        {
            flyAttackCD_now -= Time.deltaTime;
        }
        else if (flyAttackCD_now < 0)
        {
            flyAttackCD_now = 0;
        }


        totalBasicStatus.instance.refreshCD(
            lightPowerCD_now / lightPowerCD,
             flashCD_now / flashCD,
              weaveCD_now / weaveCD,
        flashAttackCD_now / flashAttackCD,
        SneakCD_now / SneakCD,
         flyAttackCD_now / flyAttackCD);
    }

    void refreshDuration()
    {
        if (lightPowerDuration_now > 0)
        {
            lightPowerDuration_now -= Time.deltaTime;
        }
        else if (lightPowerDuration_now < 0)
        {
            lightPowerDuration_now = 0;
        }

        //     public float lightPowerDuration;//光源基礎持續時間
        // public float lightPowerDuration_now;// 光源目前持續時間
        // public GameObject lightPowerDuration_UI;//光源持續時間UI


        if (SneakDuration_now > 0)
        {
            SneakDuration_now -= Time.deltaTime;
        }
        else if (SneakDuration_now < 0)
        {
            SneakDuration_now = 0;
            startToSneak = false;
            stopSneak();
        }

        totalBasicStatus.instance.refreshDuration(lightPowerDuration_now, SneakDuration_now);
    }



    // 受到傷害會呈現半透明狀態
    private void OnTriggerStay2D(Collider2D other)
    {
        // 0606
        if (other.CompareTag("VFX"))
        {

            sneak_alpha = sneak_minAlpha;

        }

    }
    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("VFX"))
        {
            sneak_alpha = 1;

        }
    }





}


