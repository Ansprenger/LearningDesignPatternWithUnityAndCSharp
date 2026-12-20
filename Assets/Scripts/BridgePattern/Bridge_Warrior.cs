using UnityEngine;

/// <summary>扩展抽象（RefinedAbstraction）：战士</summary>
public class Bridge_Warrior : Bridge_Character
{
    public Bridge_Warrior(IWeapon weapon) : base(weapon) { }

    public override void Fight()
    {
        Debug.Log("战士");
        _weapon.Attack();   // 调用桥接的武器
    }
}
