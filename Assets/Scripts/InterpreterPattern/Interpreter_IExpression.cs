/// <summary>
/// 抽象表达式（AbstractExpression）：所有表达式实现这个接口。
/// Interpret 在给定上下文中"求值"。
/// </summary>
public interface IExpression
{
    int Interpret(Interpreter_Context context);
}
