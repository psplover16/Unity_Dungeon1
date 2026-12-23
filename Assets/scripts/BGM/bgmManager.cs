using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Audio;
public class bgmManager : MonoBehaviour
{

    public static bgmManager instance;
    [Header("Title")]
    public AudioClip[] title_BGM;
    [Header("人少TownCity")]
    public AudioClip TownCitySmall_BGM;
    [Header("人多TownCity")]
    public AudioClip TownCityBig_BGM;
    // 
    [Header("低等級地下城")]
    public AudioClip dungeonLowLV_BGM;
    [Header("高等級地下城")]
    public AudioClip dungeonHightLV_BGM;
    [Header("戰鬥音樂")]
    public AudioClip battleBGM;
    [Header("Boss房間")]
    public AudioClip bossRoom_BGM;
    [Header("殺死BOSS")]
    public AudioClip killBoss_BGM;

    [Header("死亡")]
    public AudioClip death_BGM;
    // 
    public AudioMixer bgmAudioMixer;

    private void Awake()
    {

        if (instance == null)
        {
            instance = this;
            // DontDestroyOnLoad(instance);
        }

    }
private void Start() {
    DontDestroyOnLoad(gameObject);
}
    public void changeBGMVolume(float vol)
    {
        bgmAudioMixer.SetFloat("BGMVolume", vol);
    }
    // 
    public void changeAudio(){
        GetComponent<AudioSource>().clip=title_BGM[1];
        GetComponent<AudioSource>().Play();
    }
}
