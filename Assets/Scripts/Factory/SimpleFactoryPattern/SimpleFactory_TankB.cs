using UnityEngine;

public class SimpleFactory_TankB : SimpleFactory_TankBase
{
    public override void TankShoot()
    {
        Debug.Log("一次发射两枚炮弹.");
    }
}

