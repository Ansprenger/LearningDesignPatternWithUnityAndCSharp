using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 迭代器模式演示：
/// ① foreach 遍历自定义集合（底层就是迭代器）
/// ② 揭示 foreach 的底层等价写法（IEnumerator + MoveNext + Current）
/// </summary>
public class Iterator_Demo : MonoBehaviour
{
    void Start()
    {
        // ① 自定义集合 + 添加技能
        Iterator_SkillList skillList = new Iterator_SkillList();
        skillList.Add(new Iterator_Skill("火球术", 3, true));
        skillList.Add(new Iterator_Skill("冰锥术", 2, false));   // 未解锁，会被过滤
        skillList.Add(new Iterator_Skill("雷电术", 5, true));

        // ② foreach：只会遍历"已解锁"的技能（迭代器里做了过滤）
        Debug.Log("=== foreach 遍历（只显示已解锁）===");
        foreach (var skill in skillList)
            skill.ShowInfo();

        // ③ foreach 的底层等价写法（揭示迭代器原理）
        Debug.Log("=== foreach 底层等价 ===");
        IEnumerator<Iterator_Skill> it = skillList.GetEnumerator();
        while (it.MoveNext())          // MoveNext：移到下一个，返回是否还有
        {
            Iterator_Skill skill = it.Current;   // Current：当前元素
            skill.ShowInfo();
        }
    }
}
