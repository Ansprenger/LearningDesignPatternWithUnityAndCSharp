/// <summary>
/// 解析器（Parser）：把公式字符串解析成"表达式树（AST）"。
/// 支持 + 和 *，优先级 * > +（乘除先算）。
/// 简化：token 之间用空格分隔，如 "attack * 2 + level * 5"。
/// </summary>
public class Interpreter_Parser
{
    private string[] _tokens;
    private int _index;

    public IExpression Parse(string text)
    {
        _tokens = text.Split(' ');   // 按空格拆分 token
        _index = 0;
        return ParseAdd();
    }

    // 加法（最低优先级）
    private IExpression ParseAdd()
    {
        IExpression left = ParseMultiply();
        while (_index < _tokens.Length && _tokens[_index] == "+")
        {
            _index++;
            IExpression right = ParseMultiply();
            left = new Interpreter_AddExpression(left, right);
        }
        return left;
    }

    // 乘法（更高优先级）
    private IExpression ParseMultiply()
    {
        IExpression left = ParsePrimary();
        while (_index < _tokens.Length && _tokens[_index] == "*")
        {
            _index++;
            IExpression right = ParsePrimary();
            left = new Interpreter_MultiplyExpression(left, right);
        }
        return left;
    }

    // 基本单元：数字 或 变量
    private IExpression ParsePrimary()
    {
        string token = _tokens[_index++];
        if (int.TryParse(token, out int number))
            return new Interpreter_NumberExpression(number);
        else
            return new Interpreter_VariableExpression(token);
    }
}
