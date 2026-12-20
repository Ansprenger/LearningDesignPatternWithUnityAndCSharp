using System.Collections.Generic;

/// <summary>
/// 上下文（Context）：解释时的环境，存变量名 → 值。
/// 例如 "attack" → 10、"level" → 5。
/// </summary>
public class Interpreter_Context
{
    private Dictionary<string, int> _variables = new Dictionary<string, int>();

    public void SetVariable(string name, int value)
    {
        _variables[name] = value;
    }

    public int GetVariable(string name)
    {
        return _variables[name];
    }
}
