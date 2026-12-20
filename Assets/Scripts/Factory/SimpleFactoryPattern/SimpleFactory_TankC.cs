using UnityEngine;

public class SimpleFactory_TankC : SimpleFactory_TankBase
{
    public override void TankShoot()
    {
        Debug.Log("一次发射三枚炮弹.");
    }
}
