using UnityEngine;

/// <summary>
/// 观察者 1：血条 UI。订阅"血量变化"事件。
/// </summary>
public class Observer_HealthBar : MonoBehaviour
{
    [SerializeField] private Observer_Player _player;   // Inspector 拖入 Player

    private void OnEnable()
    {
        _player.OnHpChanged += OnHpChanged;   // 订阅
    }

    private void OnDisable()
    {
        _player.OnHpChanged -= OnHpChanged;   // 退订（重要！防止泄漏）
    }

    private void OnHpChanged(int hp)
    {
        Debug.Log("[血条UI] 刷新血条: " + hp);
    }
}
