using UnityEngine;

public class FactoryMethod_TankBFactory : FactoryMethod_TankFactory
{
    [SerializeField] private GameObject _prefab;   // Inspector 拖入 TankB Prefab

    private void Awake() => InitPool(_prefab, prewarm: 5);

    public override FactoryMethod_TankBase CreateTank()
    {
        var tank = _pool.Get();    // 从池取
        tank.InitTank(2, 200);     // TankB 专属参数
        return tank;
    }
}
