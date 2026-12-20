/// <summary>
/// 上下文（Context）：持有策略引用，运行时可以切换策略。
/// </summary>
public class Strategy_CalcContext
{
    private ICalc _calc;

    public Strategy_CalcContext(ICalc calc)
    {
        _calc = calc;
    }

    /// <summary>运行时切换策略（策略模式的核心能力）</summary>
    public void SetCalc(ICalc calc)
    {
        _calc = calc;
    }

    /// <summary>执行计算：委托给当前策略</summary>
    public int Operation(int numA, int numB)
    {
        return _calc.Operation(numA, numB);
    }
}
