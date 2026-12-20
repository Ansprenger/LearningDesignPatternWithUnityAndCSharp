using UnityEngine;

/// <summary>
/// 状态模式演示：角色状态机。
/// 按键：
///   W = 待机 → 移动
///   S = 移动 → 待机
///   J = 待机 → 攻击（0.5 秒后自动回待机）
///   K = 受伤（掉 50 HP，HP 归零 → 死亡）
/// </summary>
public class State_Demo : MonoBehaviour
{
    [SerializeField] private State_Character _character;   // Inspector 拖入角色

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.K))
            _character.TakeDamage(50);   // 按 K 受伤，演示死亡状态
    }
}
