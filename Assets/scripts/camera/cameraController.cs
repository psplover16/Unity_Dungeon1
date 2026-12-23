using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class cameraController : MonoBehaviour
{
    public static cameraController instance;
    public float speed; //
    public Transform target; //目前相機在哪一個房間
    public Transform lastTarget;//上一次相機的房間位置

    public float shake; //震動時間
    public float shakeAmount; //震動幅度  
    public float decreaseFactor; //一次扣幾秒數?

    private void Awake()
    {
        instance = this;
    }

    void Start() { }

    // Update is called once per frame
    void Update()
    {
        if (target != null)
        {
            transform.position = Vector3.MoveTowards(
                transform.position,
                new Vector3(target.position.x, target.position.y, transform.position.z),
                speed * Time.deltaTime
            );
        }
        // 換場景
        shakeScreen();
    }

    public void changeTarget(Transform newTarget)
    {
        lastTarget=target;
        target = newTarget;
    }

    // public IEnumerator changeTarget(Transform newTarget)
    // {
    //     target = newTarget;
    //     yield return null;
    // }
    public void shakeScreen()
    {
        if (shake > 0)
        {
            // position是世界坐标中的位置，可以理解为绝对坐标
            // localPosition是相对于父对象的位置，是相对坐标，我们在transform栏看到的是相对坐标
            transform.localPosition =
                transform.localPosition + (Vector3)Random.insideUnitCircle * shakeAmount;
            // Color Random.ColorHSV() 顏色隨機
            // Vector3 Random.insideUnitCircle 圈內位置隨機
            // Vector3 Random.insideUnitSphere 球體內位置隨機

            Vector3 temp = transform.position;
            // temp.z = -10f;
            // transform.position = temp;

            shake -= Time.deltaTime * decreaseFactor;
        }
        else
        {
            shake = 0;
        }
    }
}
