using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 敌人原型基类（原型模式）。
/// 通过"复制已有对象"来创建新对象，而不是 new。
/// 注意：这是纯 C# 类（不是 MonoBehaviour），因为原型模式克隆的是"数据对象"。
/// </summary>
public abstract class Prototype_Enemy
{
    // 字段：id、名字、血量、技能列表（List 是引用类型，用来演示浅/深拷贝的区别）
    private int id;
    private string enemyName;
    private int hp;
    private List<string> skills;

    public int Id
    {
        get { return id; }
        set { id = value; }
    }

    // 注意：字段名用 enemyName 而不是 name，避免将来改成 MonoBehaviour 时遮蔽 Object.name
    public string Name
    {
        get { return enemyName; }
        set { enemyName = value; }
    }

    public int Hp
    {
        get { return hp; }
        set { hp = value; }
    }

    public List<string> Skills
    {
        get { return skills; }
        set { skills = value; }
    }

    // 初始化
    public void InitEnemy(int id, string name, int hp, List<string> skills)
    {
        this.id = id;
        this.enemyName = name;
        this.hp = hp;
        this.skills = skills;
    }

    // ===== 原型模式核心：克隆 =====

    /// <summary>浅拷贝：只复制引用，skills 与原对象共享同一个 List（有污染风险）</summary>
    public Prototype_Enemy ShallowClone()
    {
        return (Prototype_Enemy)MemberwiseClone();
    }

    /// <summary>深拷贝：复制引用字段，skills 是独立的新 List（互不影响）</summary>
    public Prototype_Enemy DeepClone()
    {
        Prototype_Enemy clone = (Prototype_Enemy)MemberwiseClone();
        clone.skills = new List<string>(skills);   // 关键：复制 List，不再共享
        return clone;
    }

    // 抽象克隆方法：由具体原型子类决定用浅拷贝还是深拷贝
    public abstract Prototype_Enemy Clone();

    // 显示信息
    public void ShowInfo()
    {
        string skillStr = skills == null ? "无" : string.Join(",", skills);
        Debug.Log(enemyName + " (id=" + id + ", hp=" + hp + ") 技能: " + skillStr);
    }
}
