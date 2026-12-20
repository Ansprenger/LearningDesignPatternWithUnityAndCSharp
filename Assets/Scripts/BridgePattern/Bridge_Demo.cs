using UnityEngine;

/// <summary>
/// 桥接模式演示：
/// 角色（职业）和武器两个维度独立变化、自由组合。
/// 3 种角色 × 3 种武器 = 9 种组合，但只需要 6 个类（3 角色 + 3 武器）。
/// 如果用继承，需要 9 个类（战士剑/战士弓/战士法杖/.../法师法杖）。
/// </summary>
public class Bridge_Demo : MonoBehaviour
{
    void Start()
    {
        // 战士拿剑
        Bridge_Character warrior = new Bridge_Warrior(new Bridge_Sword());
        warrior.Fight();

        // 战士换弓（同一个角色换武器，不用新建类！）
        warrior.SetWeapon(new Bridge_Bow());
        warrior.Fight();

        // 弓箭手拿弓
        new Bridge_Archer(new Bridge_Bow()).Fight();

        // 法师拿剑（自由组合：法师也能用剑）
        new Bridge_Mage(new Bridge_Sword()).Fight();

        // 法师换法杖
        new Bridge_Mage(new Bridge_Staff()).Fight();
    }
}
