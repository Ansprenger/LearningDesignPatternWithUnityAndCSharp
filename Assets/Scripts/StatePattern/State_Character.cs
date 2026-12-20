using UnityEngine;

/// <summary>
/// Context（上下文）：角色。持有当前状态，把每帧的 Update 委托给当前状态。
/// 状态切换的核心：退出旧状态 → 进入新状态。
/// </summary>
public class State_Character : MonoBehaviour
{
    [SerializeField] private float _moveSpeed = 5f;
    [SerializeField] private int _maxHp = 100;

    private IState _currentState;
    private int _hp;

    public float MoveSpeed => _moveSpeed;
    public int HP => _hp;

    void Start()
    {
        _hp = _maxHp;
        ChangeState(new State_IdleState());   // 初始状态：待机
    }

    void Update()
    {
        _currentState?.Update(this);   // 把更新委托给当前状态
    }

    /// <summary>切换状态：先退出旧状态，再进入新状态</summary>
    public void ChangeState(IState newState)
    {
        _currentState?.Exit(this);
        _currentState = newState;
        _currentState.Enter(this);
    }

    /// <summary>受伤（掉血，HP 归零则进入死亡状态）</summary>
    public void TakeDamage(int damage)
    {
        _hp = Mathf.Max(0, _hp - damage);
        Debug.Log("[角色] 受到 " + damage + " 点伤害，剩余 HP " + _hp);

        if (_hp <= 0)
            ChangeState(new State_DeadState());   // 死亡是最高优先级，立即切换
    }
}
