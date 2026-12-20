using UnityEngine;

/// <summary>具体组件：玩家本体（被装饰的核心对象）</summary>
public class Decorator_Player : MonoBehaviour, IPlayerDisplay
{
    public void Display()
    {
        Debug.Log("显示玩家本体");
    }

    public void SetColor(Color color)
    {
        GetComponent<MeshRenderer>().material.color = color;
    }

    public void SetScale(Vector3 scale)
    {
        transform.localScale = scale;
    }
}
