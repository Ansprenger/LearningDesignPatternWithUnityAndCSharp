using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 享元工厂：管理共享的树类型，同一种树只创建一次。
/// </summary>
public class Flyweight_TreeFactory
{
    private Dictionary<string, Flyweight_TreeType> _types = new Dictionary<string, Flyweight_TreeType>();

    /// <summary>获取（或创建）共享的树类型：同一种树全局只有一份</summary>
    public Flyweight_TreeType GetTreeType(string name, Color color)
    {
        if (!_types.TryGetValue(name, out var type))
        {
            // 第一次才真正创建 mesh + material（内在状态，之后被共享）
            Mesh mesh = Resources.GetBuiltinResource<Mesh>("Cube.fbx");
            Material material = new Material(Shader.Find("Standard"));
            material.color = color;

            type = new Flyweight_TreeType { treeName = name, mesh = mesh, material = material };
            _types[name] = type;
            Debug.Log("[享元工厂] 新建树类型: " + name);
        }
        return _types[name];
    }

    /// <summary>当前共享的类型数量</summary>
    public int TypeCount => _types.Count;
}
