using UnityEngine;

public class SimpleFactory_TankA : SimpleFactory_TankBase
{
    public override void TankShoot()
    {
        Debug.Log("一次发射一枚炮弹.");
    }
}
