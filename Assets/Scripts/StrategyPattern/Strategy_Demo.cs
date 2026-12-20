using UnityEngine;

/// <summary>
/// 客户端：演示策略模式的"运行时切换"。
/// 同一个 Context，随时换策略（加法 ↔ 减法），不用写 if/else。
/// </summary>
public class Strategy_Demo : MonoBehaviour
{
    void Start()
    {
        // 先加法
        Strategy_CalcContext context = new Strategy_CalcContext(new Strategy_Addition());
        Debug.Log("加法: 10 + 5 = " + context.Operation(10, 5));   // 15

        // 运行时切换成减法
        context.SetCalc(new Strategy_Subtraction());
        Debug.Log("减法: 10 - 5 = " + context.Operation(10, 5));   // 5

        // 再切回加法
        context.SetCalc(new Strategy_Addition());
        Debug.Log("加法: 3 + 4 = " + context.Operation(3, 4));     // 7
    }
}
