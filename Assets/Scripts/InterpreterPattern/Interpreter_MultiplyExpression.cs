/// <summary>非终结符表达式：乘法（由左右两个子表达式组合）。</summary>
public class Interpreter_MultiplyExpression : IExpression
{
    private IExpression _left;
    private IExpression _right;

    public Interpreter_MultiplyExpression(IExpression left, IExpression right)
    {
        _left = left;
        _right = right;
    }

    public int Interpret(Interpreter_Context context)
    {
        return _left.Interpret(context) * _right.Interpret(context);
    }
}
