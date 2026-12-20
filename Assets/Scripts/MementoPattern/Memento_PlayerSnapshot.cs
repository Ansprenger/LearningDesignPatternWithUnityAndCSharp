using UnityEngine;

/// <summary>
/// 备忘录（Memento）：保存玩家状态的一个"快照"。
/// 只读（get-only），外部不能修改，只能保存和传递。
/// </summary>
public class Memento_PlayerSnapshot
{
    public Vector3 Position { get; }
    public int HP { get; }
    public int Score { get; }

    public Memento_PlayerSnapshot(Vector3 position, int hp, int score)
    {
        Position = position;
        HP = hp;
        Score = score;
    }
}
