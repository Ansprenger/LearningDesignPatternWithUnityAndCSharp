/// <summary>具体策略（ConcreteStrategy）：加法。</summary>
public class Strategy_Addition : ICalc
{
    public int Operation(int numA, int numB)
    {
        return numA + numB;
    }
}
