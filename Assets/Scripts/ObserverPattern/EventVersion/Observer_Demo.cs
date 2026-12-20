using UnityEngine;

/// <summary>
/// 观察者模式（委托事件版）演示：
/// 按空格扣血，玩家只调 TakeDamage，血条/音效/游戏管理自动响应。
/// 玩家完全不认识这些观察者 —— 这就是"解耦"。
/// </summary>
public class Observer_Demo : MonoBehaviour
{
    [SerializeField] private Observer_Player _player;

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
            _player.TakeDamage(25);   // 只调"受伤"，其余观察者通过事件自动响应
    }
}
