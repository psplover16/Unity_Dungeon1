using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System;
using System.Text.RegularExpressions;
public class charpcterTalk : MonoBehaviour
{
    const string nextwhichTextIndex = "下次跳下一個文本";//碰到行，有該值，表示下一次對話，要跳下一個文本+
    const string repeatText = "重複文本";
    const string openOptions = "selectOption";//表示下一次對話，要開啟選項模式
    public static charpcterTalk instance;
    [Header("放城市狀態(人物對話進度/是否解鎖人物)")]
    public cityStatus cityStatuses;
    [Header("對話的UI(總)")]
    public GameObject conversationUI;
    [Header("對話的UI(文字部分)")]
    public GameObject conversationTextUI;
    [Header("對話的UI(選項部分)(總)")]
    public GameObject conversation_SelectOption_UI;
    [Header("對話的UI(選項部分)(option的部分，生成用)")]
    public GameObject conversation_Option;
    [Header("對話的UI(選項部分)")]
    public GameObject optionGroup;
    public bool talking;//是否正在說話
    public bool cantDo; //是否能行動
    public List<Sprite> roleIcon;
    // 檢測是否符合開啟對話條件
    LayerMask playerLayer;
    // 
    private void Awake()
    {
        instance = this;
    }
    void Start()
    {
        playerLayer = LayerMask.GetMask("Player");
        // 每一次開啟，要先把上次對話紀錄洗白(修復對話沒結束，直接離開的bug)

    }
    public void startGame()
    {
        foreach (var roleStatus in cityStatuses.roleStatuses)
        {
            roleStatus.TextIndex = 0;
        }
    }
    // Update is called once per frame
    void Update()
    {

    }


    public bool controllFacePlayer(Vector2 startPos, float checkPlayerDistance, SpriteRenderer spr, GameObject talkNotice)
    {
        var righRay = GameManager.instance.RaycastHit_Bool(startPos, transform.right, checkPlayerDistance, playerLayer);
        var leftRay = GameManager.instance.RaycastHit_Bool(startPos, -transform.right, checkPlayerDistance, playerLayer);
        if (righRay)
        {
            spr.flipX = false;
        }
        else if (leftRay)
        {
            spr.flipX = true;
        }
        // 
        // 
        bool canTalk;
        if (righRay || leftRay)
        {
            talkNotice.SetActive(true);
            canTalk = true;
        }
        else
        {
            talkNotice.SetActive(false);
            canTalk = false;
        }
        return canTalk;
    }

    public void start_conversation(
        int who,
     List<List<string>> Alltext,
      List<List<string>> optiontext = null,
       Action once_act = null,
       List<Action> optionAct = null
    )
    {
        if (cantDo)
        {
            return;
        }
        playerController_City.instance.cantDo = true;
        var whichTextIndex = cityStatuses.roleStatuses[who].whichTextIndex; //哪個人物，對話進度到哪個腳本??
        var TextIndex = cityStatuses.roleStatuses[who].TextIndex;//上述腳本說到哪邊?
        talking = true;
        // 文檔分成，
        // 1.只說一遍的文本(奇數) 及 重複文本(repeatText)，固定放在文本 末 來判斷，屬於哪種文本
        // 分成幾種 :
        // 1.讀取到 下次跳下一個文本，直接讀下個文本
        // 2.讀取到 option提示，判斷奇偶，奇數表示只讀一遍，偶數表示 重複讀取
        // 每一次都會記錄，
        // 
        // 煥文本>跳出選項>重複文本盡頭>重複文本沒盡頭

        if (Alltext[whichTextIndex][TextIndex] == nextwhichTextIndex)
        {
            // 下次換文本
            cityStatuses.roleStatuses[who].whichTextIndex += 1;
            cityStatuses.roleStatuses[who].TextIndex = 0;
            if (once_act != null)
            {
                once_act();
            }
            else
            {
                closeConversation();
            }
        }
        else if (Alltext[whichTextIndex][TextIndex] == repeatText)
        {
            // 重複文本
            cityStatuses.roleStatuses[who].TextIndex = 0;
            closeConversation();
        }
        else if (Alltext[whichTextIndex][TextIndex] == openOptions)
        {
            // 跳出選項
            var selectOption_filiter = Alltext[whichTextIndex][TextIndex + 1];
            // 找出要對應哪個 選項腳本
            // 對話腳本最後一行 與 選項腳本相同時。挑出來
            int whichOptionList = new();
            for (int i = 0; i < optiontext.Count; i++)
            {
                if (optiontext[i][0] == selectOption_filiter)
                {
                    whichOptionList = i;
                }
            }

            // conversation_Option
            // 全部 optionGroup 關閉
            // 生成，生成數量要與文本同

            for (int i = 1; i < optiontext[whichOptionList].Count; i += 2)
            {
                var obj = Instantiate(conversation_Option);
                obj.transform.SetParent(optionGroup.transform);
                obj.transform.localScale = new Vector3(1, 1, 1);
                obj.name = ((i - 1) / 2).ToString(); //int轉str兩種方式
                // obj.name = Convert.ToString(i - 1);
                int whichActionKey = new();
                whichActionKey = Int32.Parse(optiontext[whichOptionList][i]);
                // 
                obj.gameObject.SetActive(true);
                obj.GetComponentInChildren<TMP_Text>().text = optiontext[whichOptionList][i + 1];

                obj.GetComponent<Button>().onClick.AddListener(delegate ()
                 {
                     optionAct[whichActionKey]();
                 });
            }

            ctrlConversationUI(true);
            // 判斷是否為重複文本，奇數 表示只讀一遍的文本，下次換文本
            if (
              Alltext[whichTextIndex].Count % 2 != 0
            )
            {
                cityStatuses.roleStatuses[who].whichTextIndex += 1;
                cityStatuses.roleStatuses[who].TextIndex = 0;
            }
            else
            {
                cityStatuses.roleStatuses[who].TextIndex = 0;
            }

        }
        else
        {
            // 重複行文本
            ctrlConversationUI(false);
            var textWhoSaid = Alltext[whichTextIndex][TextIndex];

            var icon = (int)Enum.Parse(typeof(conversationRole), textWhoSaid);
            conversationUI.transform.Find("talkerIcon").GetComponent<Image>().sprite = roleIcon[icon];

            var TextIndex2 = cityStatuses.roleStatuses[who].TextIndex += 1;
            // var TextIndex2 = cityStatuses.roleStatuses[who].TextIndex;

            var textData = Alltext[whichTextIndex][TextIndex2];

            conversationUI.GetComponentInChildren<TMP_Text>().text = textData;

            // 為下一次文本準備 index
            // if (Alltext[whichTextIndex].Count > TextIndex2 + 1)
            // {
            //     cityStatuses.roleStatuses[who].TextIndex += 1;
            // }
            cityStatuses.roleStatuses[who].TextIndex += 1;
        }

    }

    public void closeConversation()
    {
        conversationUI.SetActive(false);
        conversationTextUI.SetActive(false);
        conversation_SelectOption_UI.SetActive(false);
        // 
        playerController_City.instance.cantDo = false;
        talking = false;
    }

    public void ctrlConversationUI(bool isOption)
    {
        conversationUI.SetActive(true);
        conversationTextUI.SetActive(!isOption);
        conversation_SelectOption_UI.SetActive(isOption);
        // playerController_City.instance.cantDo = false;
        playerController_City.instance.cantDo = true;
    }


    public void changeConversationRoleIcon() { }
    // 把所有對話 做成List
    public List<List<string>> conversationText_ToStringList(List<TextAsset> Alltext)
    {
        List<string> tmp;
        List<List<string>> tmpp = new List<List<string>>();
        tmpp.Clear();

        foreach (var text in Alltext)
        {
            tmp = new List<string>();
            tmp.Clear();

            foreach (string item in text.text.Split("\n"))
            {
                // 用換行字元分割，有可能會把 換行字元變成空字串一起塞入
                tmp.Add(Regex.Replace(item.Replace("\n", ""), @"\s", ""));
            }

            tmpp.Add(tmp);

        }
        return tmpp;
    }


}

