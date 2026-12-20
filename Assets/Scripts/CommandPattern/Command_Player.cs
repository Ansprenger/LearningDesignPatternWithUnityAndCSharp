using UnityEngine;

/// <summary>
/// 接收者（Receiver）：真正执行操作的对象（玩家）。
/// 命令会调用它，但它自己不知道"谁"在调用、为什么要调用。
/// </summary>
public class Command_Player : MonoBehaviour
{
    [SerializeField] private float _moveDistance = 1f;

    public void Move(Vector3 direction)
    {
        transform.position += direction * _moveDistance;
        Debug.Log("[玩家] 移动到 " + transform.position);
    }
}
