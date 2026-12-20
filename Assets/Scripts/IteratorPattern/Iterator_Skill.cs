using UnityEngine;

/// <summary>元素：技能。</summary>
public class Iterator_Skill
{
    public string skillName;
    public int level;
    public bool isUnlocked;   // 是否已解锁

    public Iterator_Skill(string name, int level, bool unlocked)
    {
        skillName = name;
        this.level = level;
        isUnlocked = unlocked;
    }

    public void ShowInfo()
    {
        Debug.Log("技能: " + skillName + " (等级 " + level + ")");
    }
}
