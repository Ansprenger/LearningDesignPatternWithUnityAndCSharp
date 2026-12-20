/// <summary>终结符表达式：变量（从上下文里查值）。</summary>
public class Interpreter_VariableExpression : IExpression
{
    private string _name;

    public Interpreter_VariableExpression(string name)
    {
        _name = name;
    }

    public int Interpret(Interpreter_Context context)
    {
        return context.GetVariable(_name);
    }
}
