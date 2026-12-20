using UnityEngine;

public class FactoryMethod_TankC : FactoryMethod_TankBase
{
    public override void TankShoot()
    {
        Debug.Log("一次发射三枚炮弹.");
    }
}

