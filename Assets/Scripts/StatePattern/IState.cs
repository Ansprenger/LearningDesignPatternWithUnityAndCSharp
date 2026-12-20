/// <summary>
/// 抽象状态（State）：所有具体状态实现这个接口。
/// 三个生命周期方法：进入 / 更新 / 退出。
/// </summary>
public interface IState
{
    void Enter(State_Character character);   // 进入状态（切换进来时调用一次）
    void Update(State_Character character);  // 状态更新（每帧调用）
    void Exit(State_Character character);    // 退出状态（切换出去时调用一次）
}
