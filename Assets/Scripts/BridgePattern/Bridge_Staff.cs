using UnityEngine;

/// <summary>具体实现：法杖（魔法攻击）</summary>
public class Bridge_Staff : IWeapon
{
    public void Attack()
    {
        Debug.Log("挥舞法杖施法（魔法）");
    }
}
