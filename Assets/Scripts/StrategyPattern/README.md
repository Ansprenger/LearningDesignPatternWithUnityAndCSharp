# 策略模式（Strategy Pattern）重写版

## 改动对照（对比你的原版）

| 原版问题 | 重写后 |
|---|---|
| `Subtrction` 拼写错误 | ✅ `Subtraction` |
| `Calc` 是抽象类 | ✅ 接口 `ICalc` |
| Context 不能切换策略 | ✅ 加 `SetCalc` |
| Demo 里 `addition` 死代码 | ✅ 删掉，改为演示切换 |
| 没演示运行时切换 | ✅ 演示加法→减法→加法 |

## 文件说明

| 文件 | 角色 | 说明 |
|---|---|---|
| `ICalc.cs` | 抽象策略 | 计算接口 |
| `Strategy_Addition.cs` | 具体策略 | 加法 |
| `Strategy_Subtraction.cs` | 具体策略 | 减法 |
| `Strategy_CalcContext.cs` | 上下文 | 持有策略 + 运行时切换 |
| `Strategy_Demo.cs` | 客户端 | 演示切换 |

## 集成步骤

1. 复制所有 `.cs` 进项目
2. 场景建空物体，挂 `Strategy_Demo`
3. Play，Console 输出 15 / 5 / 7

## 核心价值

- **不用策略**：`if (op == "+") ... else if (op == "-") ...` 一堆分支，加算法要改 if/else
- **用策略**：每个算法一个类，加"乘法"只需加一个 `Strategy_Multiplication` 类，Context 和现有代码都不动（符合开闭原则）
