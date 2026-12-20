using UnityEngine;

public abstract class FactoryMethod_TankFactory : MonoBehaviour
{
    protected GameObjectPool<FactoryMethod_TankBase> _pool;

    // 子类在 Awake 里调用：用指定 Prefab 初始化自己的对象池
    protected void InitPool(GameObject prefab, int prewarm = 5)
    {
        if (prefab == null)
        {
            Debug.LogError(GetType().Name + ": Prefab 未赋值");
            return;
        }

        var component = prefab.GetComponent<FactoryMethod_TankBase>();
        if (component == null)
        {
            Debug.LogError(GetType().Name + ": Prefab 上缺少 FactoryMethod_TankBase 组件");
            return;
        }

        _pool = new GameObjectPool<FactoryMethod_TankBase>(component, prewarm, parent: transform);
    }

    // 工厂方法：由子类决定"创建哪种坦克"
    public abstract FactoryMethod_TankBase CreateTank();

    // 回收（所有子类共用）
    public void RecycleTank(FactoryMethod_TankBase tank)
    {
        if (tank == null || _pool == null) return;
        _pool.Release(tank);
    }
}
