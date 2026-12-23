using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RobotBulletController : MonoBehaviour
{
    public static RobotBulletController instance;
    public GameObject bullet;
    public Queue<GameObject> bulletList;

    [Header("一次生成數量")]
    public int bulletCount;

    private void Awake()
    {
        instance = this;
    }

    public GameObject bulletGroup;

    void Start()
    {
        bulletList = new Queue<GameObject>();
        addbullet();
    }

    void addbullet()
    {
        for (int i = 0; i < bulletCount; i++)
        {
            var temp = Instantiate(bullet);
            temp.transform.SetParent(bulletGroup.transform);
            bulletToList(temp);
        }
    }

    public GameObject getBullet(float bulletDir, float bulletSpeed)
    {
        if (bulletList.Count == 0)
        {
            addbullet();
        }
        var temp = bulletList.Dequeue();

        temp.GetComponent<RobotBullet>().dir = bulletDir;
        temp.GetComponent<RobotBullet>().speed = bulletSpeed;
        // temp.GetComponent<RobotBullet>().increasedSpeed = increasedBulletSpeed;

        Vector3 BulletStartPos;
        BulletStartPos = transform.position;

        temp.transform.position = BulletStartPos;
        temp.SetActive(true);
        return temp;
    }

    public void bulletToList(GameObject tt)
    {
        tt.SetActive(false);
        bulletList.Enqueue(tt);
    }
}
