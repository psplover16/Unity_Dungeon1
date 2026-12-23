using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class TransitionManager : MonoBehaviour
{
    public static TransitionManager instance;
    public CanvasGroup maskPannel;
    public float fadeDurction;

    private void Awake()
    {
        instance = this;
    }
    public void transition(string from, string to)
    {
        StartCoroutine(TransitionToScene(from, to));
    }
    IEnumerator TransitionToScene(string from, string to)
    {
        if (from != null)
        {
            yield return sceneFade(1);
        }
        // AsyncOperation aa = SceneManager.LoadSceneAsync(to, LoadSceneMode.Additive);
        // while (!aa.isDone)
        // {
        //     Debug.Log(aa.progress);
        //     yield return null;
        // }
        yield return SceneManager.LoadSceneAsync(to, LoadSceneMode.Additive);//添加場景到目前場景
        if (from != null)
        {
            yield return SceneManager.UnloadSceneAsync(from);//把from場景卸載
        }

        SceneManager.SetActiveScene(SceneManager.GetSceneByName(to));
        // Debug.Log(SceneManager.GetSceneByName(to).name.Length);
        // Debug.Log(SceneManager.SetActiveScene(SceneManager.GetSceneByName(to)));
        // Debug.Log(SceneManager.GetActiveScene().name);
        if (to == "city")
        {
            GameController.instance.toCityScene();
        }
        else if (to == "dungeon")
        {
            GameController.instance.toDungeonScene();
        }
        else if (to == "title")
        {
            GameController.instance.toTitleScene();
        }
        yield return sceneFade(0);
        resetAny();
    }

    IEnumerator sceneFade(int time)
    {
        // 場景切換時 變黑
        // time 1是變黑  0是變白 
        if (time == 1)
        {
            maskPannel.blocksRaycasts = true;
            while (maskPannel.alpha < 1)
            {
                maskPannel.alpha += 1 / fadeDurction * Time.deltaTime;
                yield return null;
            }
        }
        else
        {
            maskPannel.blocksRaycasts = false;
            maskPannel.alpha = 0;
        }
    }


    void resetAny()
    {
        // playerController_City.instance.cantDo = false;
        charpcterTalk.instance.talking = false;
    }

}
