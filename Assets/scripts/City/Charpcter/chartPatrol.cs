using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class chartPatrol : MonoBehaviour
{
    public List<Transform> patrolList;
    public float checkPlayerRadius;
    public LayerMask playerLair;
    public float moveSp;
    int index;//要移動到哪個巡邏點 (List
    bool isMove;
    float minDistance;//最短距離
    Coroutine tmpCoroutine;
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        partol();
    }

    // 巡邏
    void partol()
    {
        if (!checkPlayer())
        {
            if (!isMove)
            {
                checkNearPatrol();
                tmpCoroutine = StartCoroutine(move());
            }

        }
        else
        {
            StopCoroutine(tmpCoroutine);
            isMove=false;
        }
    }



    void checkNearPatrol()
    {
        minDistance = 10000;
        for (int i = 0; i < patrolList.Count; i++)
        {
            if (transform.position != patrolList[i].position)
            {
                var nowDis = Vector2.Distance(patrolList[i].position, transform.position);
                if (nowDis < minDistance)
                {
                    minDistance = nowDis;
                    index = i;
                }
            }
        }
    }

    IEnumerator move()
    {
        // 移動到該位置上
        isMove = true;
        while (transform.position != patrolList[index].position)
        {
            transform.position = Vector2.MoveTowards(transform.position, patrolList[index].position, moveSp * Time.deltaTime);
            yield return null;
        }
        isMove = false;




    }




    bool checkPlayer()
    {
        var a = Physics2D.OverlapCircle(transform.position, checkPlayerRadius, playerLair);
        return a;
    }
    private void OnDrawGizmos()
    {
        // Gizmos.DrawSphere(transform.position, checkPlayerRadius);
    }

}
