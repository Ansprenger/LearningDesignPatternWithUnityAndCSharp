using UnityEngine;

/// <summary>
/// 发起人（Originator）：需要保存/恢复状态的对象（玩家）。
/// 关键：_hp、_score 是 private，保存和恢复都由玩家自己完成（不破坏封装）。
/// </summary>
public class Memento_Player : MonoBehaviour
{
    private int _hp = 100;
    private int _score = 0;

    public void Move(Vector3 direction)
    {
        transform.position += direction;
    }

    public void TakeDamage(int damage)
    {
        _hp = Mathf.Max(0, _hp - damage);
    }

    public void AddScore(int score)
    {
        _score += score;
    }

    // ===== 备忘录模式核心 =====

    /// <summary>创建快照：玩家自己读取内部状态并打包（外部无法访问私有字段）</summary>
    public Memento_PlayerSnapshot CreateSnapshot()
    {
        return new Memento_PlayerSnapshot(transform.position, _hp, _score);
    }

    /// <summary>恢复快照：玩家自己把快照里的状态写回内部字段</summary>
    public void RestoreSnapshot(Memento_PlayerSnapshot snapshot)
    {
        transform.position = snapshot.Position;
        _hp = snapshot.HP;
        _score = snapshot.Score;
    }

    public void ShowInfo()
    {
        Debug.Log("[玩家] 位置=" + transform.position + ", HP=" + _hp + ", 分数=" + _score);
    }
}
