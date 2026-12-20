using UnityEngine;

/// <summary>具体实现：剑（近距离攻击）</summary>
public class Bridge_Sword : IWeapon
{
    public void Attack()
    {
        Debug.Log("挥剑砍击（近距离）");
    }
}
