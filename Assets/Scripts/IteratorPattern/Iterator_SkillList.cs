using System.Collections;
using System.Collections.Generic;

/// <summary>
/// 聚合（Aggregate）：技能列表。实现 IEnumerable，支持 foreach 遍历。
/// 关键：客户端不需要知道内部是 List 还是数组，只要 foreach 就能遍历。
/// </summary>
public class Iterator_SkillList : IEnumerable<Iterator_Skill>
{
    private List<Iterator_Skill> _skills = new List<Iterator_Skill>();

    public void Add(Iterator_Skill skill)
    {
        _skills.Add(skill);
    }

    /// <summary>
    /// 自定义迭代器：用 yield return 实现。
    /// 这里做了"过滤"——只返回"已解锁"的技能（这是自定义迭代器的价值）。
    /// </summary>
    public IEnumerator<Iterator_Skill> GetEnumerator()
    {
        foreach (var skill in _skills)
        {
            if (skill.isUnlocked)     // 过滤：只遍历已解锁的技能
                yield return skill;
        }
    }

    // 非泛型版本（兼容旧接口，直接转调泛型版）
    IEnumerator IEnumerable.GetEnumerator()
    {
        return GetEnumerator();
    }
}
