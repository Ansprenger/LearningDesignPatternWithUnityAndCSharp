using UnityEngine;

/// <summary>
/// 具体享元：树的"类型"（内在状态，可共享的部分）。
/// 同一种树的 mesh、材质 全局只存一份，被所有该类型的树共享。
/// </summary>
public class Flyweight_TreeType
{
    public string treeName;    // 内在状态：名称
    public Mesh mesh;          // 内在状态：网格（共享）
    public Material material;  // 内在状态：材质（共享）
}
