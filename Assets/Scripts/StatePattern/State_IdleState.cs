using UnityEngine;

/// <summary>具体状态：待机。</summary>
public class State_IdleState : IState
{
    public void Enter(State_Character character)
    {
        Debug.Log("[状态] 进入待机");
    }

    public void Update(State_Character character)
    {
        // 待机时的转换：
        if (Input.GetKeyDown(KeyCode.W))   // 按 W → 移动
            character.ChangeState(new State_MoveState());

        if (Input.GetKeyDown(KeyCode.J))   // 按 J → 攻击
            character.ChangeState(new State_AttackState());
    }

    public void Exit(State_Character character)
    {
        Debug.Log("[状态] 退出待机");
    }
}
