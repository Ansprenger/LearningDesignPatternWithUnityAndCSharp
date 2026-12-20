# 状态模式（State Pattern）示例：角色状态机

## 文件说明

| 文件 | 角色 | 说明 |
|---|---|---|
| `IState.cs` | 抽象状态 | Enter/Update/Exit 三方法 |
| `State_Character.cs` | Context | 持有当前状态 + 切换 |
| `State_IdleState.cs` | 具体状态 | 待机 |
| `State_MoveState.cs` | 具体状态 | 移动 |
| `State_AttackState.cs` | 具体状态 | 攻击 |
| `State_DeadState.cs` | 具体状态 | 死亡（终态） |
| `State_Demo.cs` | 客户端 | 演示 |

## 状态转换图

```
       W              J
待机 ──────→ 移动    待机 ──────→ 攻击
  ↑            │         ↑  0.5秒后自动回    │
  └──────S─────┘         └──────────────────┘

任意状态 ──(HP=0)──→ 死亡（终态）
```

## 集成步骤

1. 复制所有 `.cs` 进项目
2. 场景建一个物体，挂 `State_Character` 和 `State_Demo`
3. 把角色拖到 Demo 的 `_character` 字段
4. Play，按 W/S/J/K 观察状态切换

## 核心价值

**不用状态模式**（if/else 地狱）：
```csharp
if (state == "idle") { ... }
else if (state == "move") { ... }
else if (state == "attack") { ... }
else if (state == "dead") { ... }
// 加新状态要改这个 if/else 链
```

**用状态模式**：每个状态一个类，加新状态 = 加一个新类，不改 Context。
