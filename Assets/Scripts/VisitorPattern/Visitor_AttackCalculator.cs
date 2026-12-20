using UnityEngine;

/// <summary>
/// 具体访问者：计算总攻击力。
/// 每个 Visit 方法负责处理一种装备（这就是"操作"）。
/// </summary>
public class Visitor_AttackCalculator : IVisitor
{
    public int TotalAttack { get; private set; }

    public void Visit(Visitor_Weapon weapon)
    {
        TotalAttack += weapon.attack;
        Debug.Log("武器[" + weapon.name + "] 攻击力 +" + weapon.attack);
    }

    public void Visit(Visitor_Armor armor)
    {
        // 护甲不加攻击力，什么都不做
    }

    public void Visit(Visitor_Accessory accessory)
    {
        TotalAttack += accessory.attack;
        Debug.Log("饰品[" + accessory.name + "] 攻击力 +" + accessory.attack);
    }
}
