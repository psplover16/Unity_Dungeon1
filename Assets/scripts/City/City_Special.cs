using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class City_Special : MonoBehaviour
{
    public static City_Special instance;
    public cityStatus _cityStatus;
    [Header("攤販出現機率")]
    [Range(0, 1)]
    public float vendor_AppearChance;
    private void Awake()
    {
        instance = this;
    }
    private void Update()
    {
        // if(Input.GetKeyDown(KeyCode.X)){
        //     Debug.Log(Random.Range(4, 7));
        // }
    }


    public void blacksmith_conversation()
    {
        var _whichTextIndex = _cityStatus.roleStatuses[(int)conversationRole.blacksmith].whichTextIndex;
        int nowTalk = Random.Range(4, 7);
        switch (_whichTextIndex)
        {
            case 0:
                _cityStatus.roleStatuses[(int)conversationRole.blacksmith].whichTextIndex++;
                break;
            case 1:
                _cityStatus.roleStatuses[(int)conversationRole.blacksmith].whichTextIndex++;
                break;
            case 2:
                _cityStatus.roleStatuses[(int)conversationRole.blacksmith].whichTextIndex++;
                break;
            default:
                _cityStatus.roleStatuses[(int)conversationRole.blacksmith].whichTextIndex = nowTalk;
                break;
                // case 4:
                // _cityStatus.roleStatuses[(int)conversationRole.blacksmith].whichTextIndex=nowTalk;
                //     break;
                // case 5:
                //     break;
                // case 6:
                //     break;
        }
    }
    public void ctrlRoleStatus()
    {
        if (vendor_AppearChance >= Random.Range(0, 10f) / 10)
        {
            _cityStatus.roleStatuses[(int)conversationRole.vendor].getStatus = true;
        }
        else
        {
            _cityStatus.roleStatuses[(int)conversationRole.vendor].getStatus = false;
        }


    }

}
