/// <summary>终结符表达式：数字（不能再分解，直接返回自己的值）。</summary>
public class Interpreter_NumberExpression : IExpression
{
    private int _number;

    public Interpreter_NumberExpression(int number)
    {
        _number = number;
    }

    public int Interpret(Interpreter_Context context)
    {
        return _number;
    }
}
