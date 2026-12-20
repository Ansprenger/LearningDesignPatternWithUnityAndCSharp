using UnityEngine;

/// <summary>
/// 具体访问者：计算总价格。
/// 加"新操作"只需加这样一个访问者类，不改任何装备类。
/// </summary>
public class Visitor_PriceCalculator : IVisitor
{
    public int TotalPrice { get; private set; }

    public void Visit(Visitor_Weapon weapon)
    {
        TotalPrice += weapon.price;
    }

    public void Visit(Visitor_Armor armor)
    {
        TotalPrice += armor.price;
    }

    public void Visit(Visitor_Accessory accessory)
    {
        TotalPrice += accessory.price;
    }
}
