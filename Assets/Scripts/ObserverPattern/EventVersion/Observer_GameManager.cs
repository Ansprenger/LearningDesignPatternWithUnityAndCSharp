using UnityEngine;

/// <summary>
/// 观察者 3：游戏管理。只订阅"死亡"事件。
/// </summary>
public class Observer_GameManager : MonoBehaviour
{
    [SerializeField] private Observer_Player _player;

    private void OnEnable()
    {
        _player.OnPlayerDied += OnPlayerDied;
    }

    private void OnDisable()
    {
        _player.OnPlayerDied -= OnPlayerDied;
    }

    private void OnPlayerDied()
    {
        Debug.Log("[游戏管理] 玩家死亡，游戏结束！");
    }
}
