using System;
using UnityEngine;

/// <summary>
/// 主题（被观察者）：玩家。
/// 用 event 声明事件，状态变化时"发布"（Invoke），不关心有哪些观察者。
/// </summary>
public class Observer_Player : MonoBehaviour
{
    // 事件：血量变化（参数 = 新血量）
    public event Action<int> OnHpChanged;

    // 事件：玩家死亡
    public event Action OnPlayerDied;

    [SerializeField] private int _maxHp = 100;
    private int _hp;

    private void Start()
    {
        _hp = _maxHp;
    }

    /// <summary>受伤（状态变化 → 发布事件）</summary>
    public void TakeDamage(int damage)
    {
        _hp = Mathf.Max(0, _hp - damage);
        Debug.Log("[玩家] 受到 " + damage + " 点伤害，剩余血量 " + _hp);

        OnHpChanged?.Invoke(_hp);   // 发布"血量变化"（?. 表示没订阅者也不报错）

        if (_hp <= 0)
            OnPlayerDied?.Invoke(); // 发布"死亡"
    }
}
