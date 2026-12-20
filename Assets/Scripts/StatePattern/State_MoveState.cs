using UnityEngine;

/// <summary>具体状态：移动。</summary>
public class State_MoveState : IState
{
    public void Enter(State_Character character)
    {
        Debug.Log("[状态] 进入移动");
    }

    public void Update(State_Character character)
    {
        // 移动逻辑：向前走
        character.transform.Translate(Vector3.forward * character.MoveSpeed * Time.deltaTime);

        // 移动时的转换：按 S → 停下（回待机）
        if (Input.GetKeyDown(KeyCode.S))
            character.ChangeState(new State_IdleState());
    }

    public void Exit(State_Character character)
    {
        Debug.Log("[状态] 退出移动");
    }
}
