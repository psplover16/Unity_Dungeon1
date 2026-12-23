using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "skillData", menuName = "Status Value/new skillData")]
public class skillData : ScriptableObject
{

    public List<skillDataModel> AllSkillData;
}
[System.Serializable]
public class skillDataModel
{
    public string skillName;
    public Sprite sprite;
    [TextArea]
    public string descript;
    public int price;

}