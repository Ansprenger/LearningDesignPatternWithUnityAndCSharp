using UnityEngine;

public class FactoryMethod_TankAFactory : FactoryMethod_TankFactory
{
    [SerializeField] private GameObject _prefab;   // Inspector 拖入 TankA Prefab

    private void Awake() => InitPool(_prefab, prewarm: 5);

    public override FactoryMethod_TankBase CreateTank()
    {
        var tank = _pool.Get();    // 从池取
        tank.InitTank(1, 100);     // TankA 专属参数
        return tank;
    }

}
