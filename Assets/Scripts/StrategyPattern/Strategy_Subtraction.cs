/// <summary>具体策略（ConcreteStrategy）：减法。</summary>
public class Strategy_Subtraction : ICalc
{
    public int Operation(int numA, int numB)
    {
        return numA - numB;
    }
}
