using UnityEngine;

public class FactoryMethod_TankDFactory : FactoryMethod_TankFactory
{
    [SerializeField] private GameObject _prefab;   // Inspector 拖入 TankD Prefab

    private void Awake() => InitPool(_prefab, prewarm: 5);

    public override FactoryMethod_TankBase CreateTank()
    {
        var tank = _pool.Get();    // 从池取
        tank.InitTank(4, 400);     // TankD 专属参数
        return tank;
    }
}
