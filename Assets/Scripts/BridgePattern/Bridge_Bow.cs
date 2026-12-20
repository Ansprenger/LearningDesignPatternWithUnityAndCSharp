using UnityEngine;

/// <summary>具体实现：弓（远程攻击）</summary>
public class Bridge_Bow : IWeapon
{
    public void Attack()
    {
        Debug.Log("拉弓射箭（远程）");
    }
}
