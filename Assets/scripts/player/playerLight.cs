using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public class playerLight : MonoBehaviour
{
    public GameObject playerPos;
    public float lightPower_MaxRadius => GetComponentInParent<playerController>().lightPower_MaxRadius;
    public float lightPower_MaxIntensity => GetComponentInParent<playerController>().lightPower_MaxIntensity;
    public float lightPowerDuration;
    [Header("開啟時有粒子特效")]
    public GameObject particle;
    [Header("表演動畫秒數")]
    public float lightAniSec1;//放大
    public bool lightAniSec1_Status;
    public float lightAniSec2;//縮減
    public bool lightAniSec2_Status;

    public float lightAniSec3;//消失

    [Header("開啟時放大倍率")]
    public float lightEnlargeRadius;
    public float lightEnlargeIntensity;


    // 
    [Header("目前光範圍，觀察用")]

    public float lightPower_NowRadius;
    [Header("目前光亮度，觀察用")]
    public float lightPower_NowIntensity;
    void Awake()
    {


    }
    private void OnEnable()
    {
        particle.SetActive(true);
        lightPowerDuration = GetComponentInParent<playerController>().lightPowerDuration;
        changeLight(0, 0);
        lightPower_NowRadius = 0;
        lightPower_NowIntensity = 0;
        lightAniSec1_Status = true;
        lightAniSec2_Status = false;
    }

    void Update()
    {
        lightPowerDuration -= Time.deltaTime;
        if (lightPowerDuration <= 0)
        {
            LightDisableAni();
            return;
        }
        LightEnableAni();

    }




    void LightDisableAni()
    {
        lightPower_NowRadius -= lightPower_MaxRadius / lightAniSec3 * Time.deltaTime;
        lightPower_NowIntensity -= lightPower_MaxIntensity / lightAniSec3 * Time.deltaTime;
        if ((lightPower_NowRadius <= 0) || (lightPower_NowIntensity <= 0))
        {

            lightPower_NowRadius = 0;
            lightPower_NowIntensity = 0;
            gameObject.SetActive(false);
        }


        changeLight(lightPower_NowRadius, lightPower_NowIntensity);
    }


    void LightEnableAni()
    {
        if (lightAniSec1_Status && !lightAniSec2_Status)
        {
            lightPower_NowRadius += lightPower_MaxRadius * lightEnlargeRadius / lightAniSec1 * Time.deltaTime;
            lightPower_NowIntensity += lightPower_MaxIntensity * lightEnlargeIntensity / lightAniSec1 * Time.deltaTime;
            if ((lightPower_NowRadius >= lightPower_MaxRadius * lightEnlargeRadius) || (lightPower_NowIntensity >= lightPower_MaxIntensity * lightEnlargeIntensity))
            {
                lightPower_NowRadius = lightPower_MaxRadius * lightEnlargeRadius;
                lightPower_NowIntensity = lightPower_MaxIntensity * lightEnlargeIntensity;
                lightAniSec1_Status = false;
                lightAniSec2_Status = true;
            }

        }
        else if (!lightAniSec1_Status && lightAniSec2_Status)
        {

            lightPower_NowRadius += lightPower_MaxRadius * (1 - lightEnlargeRadius) / lightAniSec2 * Time.deltaTime;
            lightPower_NowIntensity += lightPower_MaxIntensity * (1 - lightEnlargeIntensity) / lightAniSec2 * Time.deltaTime;
            if ((lightPower_NowRadius < lightPower_MaxRadius) || (lightPower_NowIntensity < lightPower_MaxIntensity))
            {
                lightPower_NowRadius = lightPower_MaxRadius;
                lightPower_NowIntensity = lightPower_MaxIntensity;
                lightAniSec1_Status = false;
                lightAniSec2_Status = false;

                particle.SetActive(false);
            }
        }

        if (!lightAniSec1_Status && !lightAniSec2_Status)
        {
            return;
        }


        changeLight(lightPower_NowRadius, lightPower_NowIntensity);
    }


    public void changeLight(float lightRadius, float lightPower)
    {
        // 調整光範圍/亮度
        // 光照(3D)範圍，光照最大範圍約為 半徑 一半處
        // GetComponent<Light2D>()
        GetComponent<UnityEngine.Rendering.Universal.Light2D>().pointLightOuterRadius = lightRadius;

        // // 調整亮度
        GetComponent<UnityEngine.Rendering.Universal.Light2D>().intensity = lightPower;


        // .range = lightRadius;
        // Vector3 tempLightPoinsPos = playerPos.transform.position;
        // tempLightPoinsPos.z = lightRadius / 2 * -1;
        // transform.position = tempLightPoinsPos;
        // // 調整亮度
        // GetComponent<Light>().intensity = lightPower;
    }

}
