using UnityEngine;

/// <summary>
/// 解释器模式演示：解析技能公式字符串并求值。
/// 公式："attack * 2 + level * 5"（attack=10, level=5 → 结果 45）
/// </summary>
public class Interpreter_Demo : MonoBehaviour
{
    void Start()
    {
        // ① 上下文：设置变量值
        Interpreter_Context context = new Interpreter_Context();
        context.SetVariable("attack", 10);
        context.SetVariable("level", 5);

        // ② 解析公式字符串 → 构建表达式树（AST）
        Interpreter_Parser parser = new Interpreter_Parser();
        IExpression expression = parser.Parse("attack * 2 + level * 5");

        // ③ 解释执行（求值）
        int result = expression.Interpret(context);
        Debug.Log("技能伤害 = " + result);   // 10*2 + 5*5 = 45
    }
}
