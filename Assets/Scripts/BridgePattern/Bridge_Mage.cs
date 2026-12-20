using UnityEngine;

/// <summary>扩展抽象：法师</summary>
public class Bridge_Mage : Bridge_Character
{
    public Bridge_Mage(IWeapon weapon) : base(weapon) { }

    public override void Fight()
    {
        Debug.Log("法师");
        _weapon.Attack();
    }
}
