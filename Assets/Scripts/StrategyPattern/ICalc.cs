/// <summary>
/// 抽象策略（Strategy）：计算的统一接口。
/// 用接口而非抽象类（策略本质是无状态的算法，接口更轻量）。
/// </summary>
public interface ICalc
{
    int Operation(int numA, int numB);
}
