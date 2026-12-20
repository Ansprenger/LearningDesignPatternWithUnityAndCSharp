using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 调用者（Invoker）：输入处理 + 撤销栈。
/// 关键：它不直接调 player.Move()，而是创建"命令对象"并执行，
/// 这样命令可以被存起来（撤销）、排队（延迟）、序列化（回放）。
/// </summary>
public class Command_InputHandler : MonoBehaviour
{
    [SerializeField] private Command_Player _player;

    private Stack<ICommand> _undoStack = new Stack<ICommand>();   // 撤销栈

    void Update()
    {
        ICommand command = null;

        if (Input.GetKeyDown(KeyCode.W)) command = new Command_MoveCommand(_player, Vector3.forward);
        else if (Input.GetKeyDown(KeyCode.S)) command = new Command_MoveCommand(_player, Vector3.back);
        else if (Input.GetKeyDown(KeyCode.A)) command = new Command_MoveCommand(_player, Vector3.left);
        else if (Input.GetKeyDown(KeyCode.D)) command = new Command_MoveCommand(_player, Vector3.right);

        if (command != null)
        {
            command.Execute();          // ① 执行命令
            _undoStack.Push(command);   // ② 压入撤销栈（供撤销）
        }

        // 按 Z：撤销上一步
        if (Input.GetKeyDown(KeyCode.Z) && _undoStack.Count > 0)
        {
            ICommand undo = _undoStack.Pop();   // 弹出最近的一条命令
            undo.Undo();                        // 撤销它
            Debug.Log("[输入] 撤销上一步");
        }
    }
}
