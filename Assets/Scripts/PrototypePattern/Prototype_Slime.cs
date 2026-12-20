using System.Collections.Generic;

/// <summary>具体原型：史莱姆（作为"模板"，克隆后微调生成变体）</summary>
public class Prototype_Slime : Prototype_Enemy
{
    public Prototype_Slime()
    {
        // 原型（模板）自带一套默认值
        InitEnemy(1, "史莱姆", 100, new List<string> { "撞击", "分裂" });
    }

    public override Prototype_Enemy Clone()
    {
        // 用深拷贝：每个克隆拥有独立的技能 List，互不污染
        return DeepClone();
    }
}
