using UnityEngine;

/// <summary>扩展抽象：弓箭手</summary>
public class Bridge_Archer : Bridge_Character
{
    public Bridge_Archer(IWeapon weapon) : base(weapon) { }

    public override void Fight()
    {
        Debug.Log("弓箭手");
        _weapon.Attack();
    }
}
