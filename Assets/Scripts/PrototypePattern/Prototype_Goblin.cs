using System.Collections.Generic;

/// <summary>具体原型：哥布林</summary>
public class Prototype_Goblin : Prototype_Enemy
{
    public Prototype_Goblin()
    {
        InitEnemy(2, "哥布林", 200, new List<string> { "挥砍", "投石" });
    }

    public override Prototype_Enemy Clone()
    {
        return DeepClone();
    }
}
