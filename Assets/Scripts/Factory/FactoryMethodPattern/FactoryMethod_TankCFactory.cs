using UnityEngine;

public class FactoryMethod_TankCFactory : FactoryMethod_TankFactory
{
    [SerializeField] private GameObject _prefab;   // Inspector 拖入 TankC Prefab

    private void Awake() => InitPool(_prefab, prewarm: 5);

    public override FactoryMethod_TankBase CreateTank()
    {
        var tank = _pool.Get();    // 从池取
        tank.InitTank(3, 300);     // TankC 专属参数
        return tank;
    }
}
