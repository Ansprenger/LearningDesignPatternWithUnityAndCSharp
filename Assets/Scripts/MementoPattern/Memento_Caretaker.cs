using UnityEngine;

/// <summary>
/// 管理者（Caretaker）：负责保存/加载快照。
/// 注意：它只"保存快照对象"，不读取/修改快照里的内容（那是玩家自己的事）。
/// </summary>
public class Memento_Caretaker : MonoBehaviour
{
    [SerializeField] private Memento_Player _player;   // Inspector 拖入玩家

    private Memento_PlayerSnapshot _savedSnapshot;     // 保存的快照

    void Update()
    {
        // 玩家操作
        if (Input.GetKeyDown(KeyCode.W)) _player.Move(Vector3.forward);
        if (Input.GetKeyDown(KeyCode.K)) _player.TakeDamage(20);
        if (Input.GetKeyDown(KeyCode.P)) _player.AddScore(10);

        // 按 S：存档（保存快照）
        if (Input.GetKeyDown(KeyCode.S))
        {
            _savedSnapshot = _player.CreateSnapshot();
            Debug.Log("[存档] 已保存快照");
            _player.ShowInfo();
        }

        // 按 L：读档（恢复快照）
        if (Input.GetKeyDown(KeyCode.L) && _savedSnapshot != null)
        {
            _player.RestoreSnapshot(_savedSnapshot);
            Debug.Log("[读档] 已恢复快照");
            _player.ShowInfo();
        }
    }
}
