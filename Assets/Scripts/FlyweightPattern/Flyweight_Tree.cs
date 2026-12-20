using UnityEngine;

/// <summary>
/// 客户端对象：每棵树一个实例，只保存"外在状态"（位置、缩放）。
/// 内在状态（mesh、material）通过引用共享的 Flyweight_TreeType。
/// </summary>
public class Flyweight_Tree : MonoBehaviour
{
    private Flyweight_TreeType _treeType;   // 引用共享的享元
    private Vector3 _position;              // 外在状态：位置
    private Vector3 _scale;                 // 外在状态：缩放

    public void Init(Flyweight_TreeType treeType, Vector3 position, Vector3 scale)
    {
        _treeType = treeType;
        _position = position;
        _scale = scale;
        ApplyVisual();
    }

    private void ApplyVisual()
    {
        // 用共享的 mesh / material —— 这就是 Unity 里的享元（sharedMesh / sharedMaterial）
        var filter = gameObject.AddComponent<MeshFilter>();
        filter.sharedMesh = _treeType.mesh;

        var renderer = gameObject.AddComponent<MeshRenderer>();
        renderer.sharedMaterial = _treeType.material;

        transform.position = _position;
        transform.localScale = _scale;
    }
}
