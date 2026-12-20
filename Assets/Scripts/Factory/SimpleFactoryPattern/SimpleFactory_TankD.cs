using UnityEngine;

public class SimpleFactory_TankD : SimpleFactory_TankBase
{
    public override void TankShoot()
    {
        Debug.Log("一次发射四枚炮弹.");
    }

}
