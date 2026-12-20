# 命令模式（Command Pattern）示例：可撤销的移动

## 文件说明

| 文件 | 角色 | 说明 |
|---|---|---|
| `ICommand.cs` | 抽象命令 | Execute / Undo |
| `Command_Player.cs` | 接收者 | 玩家，执行移动 |
| `Command_MoveCommand.cs` | 具体命令 | 移动命令（绑定玩家 + 方向） |
| `Command_InputHandler.cs` | 调用者 | 输入 + 撤销栈 |

## 集成步骤

1. 复制所有 `.cs` 进项目
2. 场景建一个物体，挂 `Command_Player` 和 `Command_InputHandler`
3. 把玩家拖到 InputHandler 的 `_player` 字段
4. Play

## 操作

| 按键 | 效果 |
|---|---|
| W / S / A / D | 移动（各方向） |
| Z | 撤销上一步（反向移回） |

## 核心价值

把"操作"封装成对象（命令），从而可以：
1. **撤销/重做**：命令存进栈，Undo 反向执行
2. **排队/延迟**：命令存进队列，按顺序/延迟执行
3. **回放**：命令序列化，记录玩家操作，回放
4. **解耦**：调用者（InputHandler）不认识执行者（Player 的内部），只认命令

## 对比：直接调用 vs 命令

```csharp
// 直接调用（耦合）：
if (Input.GetKeyDown(KeyCode.W)) _player.Move(Vector3.forward);
// ↑ 调用了就执行了，无法撤销，无法排队

// 命令模式（解耦 + 可撤销）：
ICommand cmd = new Command_MoveCommand(_player, Vector3.forward);
cmd.Execute();
_undoStack.Push(cmd);   // 存起来，随时能撤销
```
