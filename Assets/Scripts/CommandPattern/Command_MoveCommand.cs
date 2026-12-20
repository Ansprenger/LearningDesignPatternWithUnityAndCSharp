using UnityEngine;

/// <summary>
/// 具体命令（ConcreteCommand）：移动命令。
/// 绑定一个 Receiver（玩家），Execute 调用玩家正向移动，Undo 反向移动。
/// </summary>
public class Command_MoveCommand : ICommand
{
    private Command_Player _player;
    private Vector3 _direction;

    public Command_MoveCommand(Command_Player player, Vector3 direction)
    {
        _player = player;
        _direction = direction;
    }

    public void Execute()
    {
        _player.Move(_direction);   // 执行：正向移动
    }

    public void Undo()
    {
        _player.Move(-_direction);  // 撤销：反向移动
    }
}
