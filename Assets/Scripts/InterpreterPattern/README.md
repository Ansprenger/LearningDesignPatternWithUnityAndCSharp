# 解释器模式（Interpreter Pattern）示例：技能公式解析

## 文件说明

| 文件 | 角色 | 说明 |
|---|---|---|
| `Interpreter_Context.cs` | 上下文 | 变量名 → 值 |
| `Interpreter_IExpression.cs` | 抽象表达式 | Interpret 接口 |
| `Interpreter_NumberExpression.cs` | 终结符 | 数字 |
| `Interpreter_VariableExpression.cs` | 终结符 | 变量 |
| `Interpreter_AddExpression.cs` | 非终结符 | 加法 |
| `Interpreter_MultiplyExpression.cs` | 非终结符 | 乘法 |
| `Interpreter_Parser.cs` | 解析器 | 字符串 → 表达式树 |
| `Interpreter_Demo.cs` | 客户端 | 演示 |

## 集成步骤

1. 复制所有 `.cs` 进项目
2. 场景建空物体，挂 `Interpreter_Demo`
3. Play，Console 输出 "技能伤害 = 45"

## 核心流程

```
公式字符串 "attack * 2 + level * 5"
   ↓ ① 词法分析：拆成 token
[attack] [*] [2] [+] [level] [*] [5]
   ↓ ② 语法分析：构建表达式树（AST）
        Add(+)
       /      \
  Multiply(*) Multiply(*)
    /    \      /    \
 attack  2    level  5
   ↓ ③ 解释执行：递归求值
(10*2) + (5*5) = 45
```

## 核心概念

- **终结符**：不能再分解的语法单元（数字、变量）
- **非终结符**：由其他表达式组合（加法、乘法）
- **上下文**：解释时的环境（变量值）

## 为什么冷门

- 只适合"简单文法"（四则运算、简单 DSL）
- 复杂文法（如完整编程语言）要用专门解析器（ANTLR、yacc）
- 游戏里很少需要自定义语言

## 和访问者模式的关系

- 解释器模式：**构建** AST + 求值（关注"怎么表达和执行语言"）
- 访问者模式：**遍历** AST 做各种操作（关注"怎么给树加操作"）
