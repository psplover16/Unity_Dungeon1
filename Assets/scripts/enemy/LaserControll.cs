using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LaserControll : MonoBehaviour
{
    [Header("雷射光線及beam顏色")]
    public Color color = new Color(191 / 255, 36 / 255, 0); //
    [Header("HDR COLOR")]
    public float colorIntensity = 4.3f;//與一般color相比，多了此參數，若>1 則會有眩光效果 bloom
    [Header("Beam顏色用，比particle相比，稍微增強")]
    public float beamColorEnhance = 1;

    [Header("激光")]
    public float maxLenth = 100;
    public float thickNess = 9;
    public float noiseScale = 3.14f;//噪聲變形
    public GameObject startVFX;
    public GameObject endVFX;

    private LineRenderer line;
public LayerMask laserLayer;

    private void Awake()
    {
        line = GetComponentInChildren<LineRenderer>();

        line.material.color = color * colorIntensity;
        line.material.SetFloat("_laserThickness", thickNess);
        line.material.SetFloat("_laserScale", noiseScale);


        ParticleSystem[] particles = transform.GetComponentsInChildren<ParticleSystem>();
        foreach (ParticleSystem p in particles)
        {
            Renderer r = p.GetComponent<Renderer>();
            r.material.SetColor("_EmissionColor", color * (colorIntensity + beamColorEnhance));
        }
    }


    private void Start()
    {
        updateEndPos();
    }
    private void Update()
    {
        updateEndPos();
    }


    void updatePos(Vector2 startPos, Vector2 dir)
    {
        dir = dir.normalized;
        transform.position = startPos;
        float rotationz = Mathf.Atan2(dir.y, dir.x);//randian
        transform.rotation = Quaternion.Euler(0, 0, rotationz + Mathf.Rad2Deg);
    }
    void updateEndPos()
    {
        Vector2 startPos = transform.position;
        float rotationZ = transform.rotation.eulerAngles.z;//歐拉角度
        rotationZ *= Mathf.Deg2Rad;//弧度，度到弧度换算常量  (PI * 2) / 360

        Vector2 direction = new Vector2(Mathf.Cos(rotationZ), Mathf.Sin(rotationZ)); //算出雷射光射向的方向
        RaycastHit2D hit = Physics2D.Raycast(startPos, direction.normalized,maxLenth,laserLayer);
        float length = maxLenth;
        float laserEndRotationm = 180;
        if (hit)
        {
            // Debug.Log(hit.transform.name);
            length = (hit.point - startPos).magnitude;//取兩點間向量長度

            // 下面要 讓碰撞平面法線方向一致
            laserEndRotationm = Vector2.Angle(direction, hit.normal);//激光點末端旋轉向量，返回 from 与 to 之间的无符号角度(度)
        }
        // 設置線 起始點與終點
        line.SetPosition(1, new Vector2(length, 0));

        Vector2 endPos = startPos + length * direction;
        startVFX.transform.position = startPos;
        endVFX.transform.position = endPos;
        endVFX.transform.rotation = Quaternion.Euler(0, 0, laserEndRotationm);
    }


}
