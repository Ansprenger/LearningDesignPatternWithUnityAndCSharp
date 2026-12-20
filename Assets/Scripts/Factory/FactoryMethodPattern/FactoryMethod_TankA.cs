using UnityEngine;

public class FactoryMethod_TankA : FactoryMethod_TankBase
{
    public override void TankShoot()
    {
        Debug.Log("一次发射一枚炮弹.");
    }
}

