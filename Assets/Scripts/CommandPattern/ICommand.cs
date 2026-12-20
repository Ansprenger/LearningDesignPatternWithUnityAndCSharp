/// <summary>
/// 抽象命令（Command）：所有具体命令实现这个接口。
/// Execute 执行，Undo 撤销。
/// </summary>
public interface ICommand
{
    void Execute();   // 执行命令
    void Undo();      // 撤销命令
}
