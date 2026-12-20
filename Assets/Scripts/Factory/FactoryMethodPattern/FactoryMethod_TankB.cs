using UnityEngine;

public class FactoryMethod_TankB : FactoryMethod_TankBase
{
    public override void TankShoot()
    {
        Debug.Log("一次发射两枚炮弹.");
    }
}

