using UnityEngine;

/// <summary>
/// 享元模式演示：创建 1000 棵树，但只共享 3 种树类型。
/// 对比：如果不用享元，每棵树都各存一份 mesh/material，内存浪费。
/// </summary>
public class Flyweight_Demo : MonoBehaviour
{
    [SerializeField] private int _treeCount = 1000;

    private Flyweight_TreeFactory _factory;

    void Start()
    {
        _factory = new Flyweight_TreeFactory();

        for (int i = 0; i < _treeCount; i++)
        {
            // 随机选一种树 + 颜色
            string name;
            Color color;
            float r = Random.value;
            if (r < 0.33f) { name = "松树"; color = Color.green; }
            else if (r < 0.66f) { name = "橡树"; color = new Color(0.4f, 0.8f, 0.2f); }
            else { name = "枫树"; color = Color.red; }

            // 从工厂拿"共享"的树类型（同一种只创建一次）
            Flyweight_TreeType type = _factory.GetTreeType(name, color);

            // 创建一棵树（只存外在状态：位置/缩放）
            GameObject go = new GameObject(name + "_" + i);
            Flyweight_Tree tree = go.AddComponent<Flyweight_Tree>();
            tree.Init(type, Random.insideUnitSphere * 20f, Vector3.one * Random.Range(0.5f, 2f));
        }

        Debug.Log("共创建 " + _treeCount + " 棵树，但只共享 " + _factory.TypeCount + " 种树类型");
    }
}
