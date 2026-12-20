using UnityEngine;

/// <summary>
/// 观察者 2：音效。订阅"血量变化"和"死亡"两个事件。
/// </summary>
public class Observer_Audio : MonoBehaviour
{
    [SerializeField] private Observer_Player _player;

    private void OnEnable()
    {
        _player.OnHpChanged += OnHurt;
        _player.OnPlayerDied += OnDie;
    }

    private void OnDisable()
    {
        _player.OnHpChanged -= OnHurt;
        _player.OnPlayerDied -= OnDie;
    }

    private void OnHurt(int hp)
    {
        Debug.Log("[音效] 播放受击音效（剩余 " + hp + "）");
    }

    private void OnDie()
    {
        Debug.Log("[音效] 播放死亡音效");
    }
}
