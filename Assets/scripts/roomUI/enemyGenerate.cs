using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class enemyGenerate : MonoBehaviour
{
    public int enemyCount;
    public List<GameObject> enemy;
    public List<float> enemyMaxDistanceX,
        enemyMaxDistanceY;

    void Start()
    {
        for (int i = 0; i < enemyCount; i++)
        {
            //從敵人物件中，隨機挑一個生成，直到場上有指定的敵人數量
            int a = Random.Range(0, enemy.Count); //從敵人物件中，隨機挑一個

            Vector3 tempEnemyPos = transform.Find("RoomArea").position;
            if (transform.name != "BossRoom")
            {

                tempEnemyPos.x += Random.Range(enemyMaxDistanceX[0], enemyMaxDistanceX[1]);
                tempEnemyPos.y += Random.Range(enemyMaxDistanceY[0], enemyMaxDistanceY[1]);
            }
            GameObject temp = Instantiate(enemy[a], tempEnemyPos, Quaternion.identity);
            temp.transform.SetParent(transform);
            temp.name = enemy[a].name;
            if(transform.name=="BossRoom"){
               temp.transform.Find("main").gameObject.SetActive(false);
            }
        }
    }

    // Update is called once per frame
    void Update() { }
}
