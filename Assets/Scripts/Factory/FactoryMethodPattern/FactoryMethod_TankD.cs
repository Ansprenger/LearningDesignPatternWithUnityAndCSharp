using UnityEngine;

public class FactoryMethod_TankD : FactoryMethod_TankBase
{
    public override void TankShoot()
    {
        Debug.Log("一次发射四枚炮弹.");
    }
}

