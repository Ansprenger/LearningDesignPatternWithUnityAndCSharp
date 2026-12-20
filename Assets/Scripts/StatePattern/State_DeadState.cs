using UnityEngine;

/// <summary>具体状态：死亡（终态，进入后不再切换）。</summary>
public class State_DeadState : IState
{
    public void Enter(State_Character character)
    {
        Debug.Log("[状态] 进入死亡，游戏结束");
    }

    public void Update(State_Character character)
    {
        // 死亡是终态，不再有任何转换，什么都不做
    }

    public void Exit(State_Character character)
    {
        // 不会退出死亡状态
    }
}
