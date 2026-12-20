using UnityEngine;

public class SimpleFactory_TankFactory : MonoBehaviour
{
    private GameObject prefab_TankA;
    private GameObject prefab_TankB;
    private GameObject prefab_TankC;
    private GameObject prefab_TankD;

    void Start()
    {
        prefab_TankA = Resources.Load<GameObject>("SimpleFactory/TankA");
        prefab_TankB = Resources.Load<GameObject>("SimpleFactory/TankB");
        prefab_TankC = Resources.Load<GameObject>("SimpleFactory/TankC");
        prefab_TankD = Resources.Load<GameObject>("SimpleFactory/TankD");
    }

    public SimpleFactory_TankBase CreateTank(string tankName)
    {
        GameObject prefab = null;
        switch (tankName)
        {
            case "TankA": prefab = prefab_TankA; break;
            case "TankB": prefab = prefab_TankB; break;
            case "TankC": prefab = prefab_TankC; break;
            case "TankD": prefab = prefab_TankD; break;
            default:
                Debug.LogError("未知坦克类型: " + tankName);
                return null;
        }

        if (prefab == null) { Debug.LogError("Prefab 未加载成功"); return null; }

        // 1) 先实例化
        GameObject go = Instantiate(prefab);
        if (go == null) { Debug.LogError("实例化失败"); return null; }

        // 2) 拿到实例上的组件
        SimpleFactory_TankBase tank = go.GetComponent<SimpleFactory_TankBase>();
        if (tank == null) { Debug.LogError("Prefab 上缺少 TankBase 组件"); return null; }

        // 3) 在【实例 tank】上调用 InitTank，而不是 prefab 上
        switch (tankName)
        {
            case "TankA": tank.InitTank(1, 100); break;
            case "TankB": tank.InitTank(2, 200); break;
            case "TankC": tank.InitTank(3, 300); break;
            case "TankD": tank.InitTank(4, 400); break;
        }

        // 4) 只负责创建并返回
        return tank;
    }
}
