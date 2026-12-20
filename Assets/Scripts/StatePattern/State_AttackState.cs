using UnityEngine;

/// <summary>具体状态：攻击。持续 0.5 秒后自动回到待机。</summary>
public class State_AttackState : IState
{
    private float _timer;

    public void Enter(State_Character character)
    {
        _timer = 0f;
        Debug.Log("[状态] 进入攻击");
    }

    public void Update(State_Character character)
    {
        _timer += Time.deltaTime;

        // 攻击持续 0.5 秒，结束后自动回待机（状态自动转换）
        if (_timer >= 0.5f)
            character.ChangeState(new State_IdleState());
    }

    public void Exit(State_Character character)
    {
        Debug.Log("[状态] 退出攻击");
    }
}
