using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 访问者模式演示：对同一批装备，用不同的"访问者"做不同的操作。
/// </summary>
public class Visitor_Demo : MonoBehaviour
{
    void Start()
    {
        // 装备列表（元素）
        List<Visitor_Equipment> equipments = new List<Visitor_Equipment>
        {
            new Visitor_Weapon { name = "铁剑", attack = 15, price = 100 },
            new Visitor_Armor { name = "铠甲", defense = 30, price = 200 },
            new Visitor_Accessory { name = "力量戒指", attack = 5, price = 50 },
        };

        // ① 访问者1：算总攻击力
        Visitor_AttackCalculator attackCalc = new Visitor_AttackCalculator();
        foreach (var e in equipments)
            e.Accept(attackCalc);                       // 每个装备接受"算攻击"访问者
        Debug.Log(">>> 总攻击力 = " + attackCalc.TotalAttack);

        // ② 访问者2：算总价格（同一个装备列表，不同的操作）
        Visitor_PriceCalculator priceCalc = new Visitor_PriceCalculator();
        foreach (var e in equipments)
            e.Accept(priceCalc);                        // 每个装备接受"算价格"访问者
        Debug.Log(">>> 总价格 = " + priceCalc.TotalPrice);
    }
}
