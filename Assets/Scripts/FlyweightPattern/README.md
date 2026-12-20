# 享元模式（Flyweight Pattern）示例

## 文件说明

| 文件 | 角色 | 说明 |
|---|---|---|
| `Flyweight_TreeType.cs` | 具体享元 | 内在状态（mesh/material），被共享 |
| `Flyweight_TreeFactory.cs` | 享元工厂 | 管理共享类型，同一种只建一次 |
| `Flyweight_Tree.cs` | 客户端对象 | 外在状态（位置/缩放），每棵树一个 |
| `Flyweight_Demo.cs` | 客户端 | 创建 1000 棵树 |

## 集成步骤

1. 复制所有 `.cs` 进项目
2. 场景建空物体，挂 `Flyweight_Demo`
3. Play

## 观察结果

- **Hierarchy**：1000 个 GameObject（每棵树一个）
- **Console**：只有 3 条"新建树类型"日志 + 最后一条"只共享 3 种树类型"
- **关键**：1000 棵树共享 3 份 mesh/material，而不是 1000 份

## 核心概念

- **内在状态（共享）**：树的名称、mesh、material —— 同一种树完全一样
- **外在状态（每个实例）**：位置、缩放 —— 每棵树不同
- 1000 棵树共享 3 个 `Flyweight_TreeType`

## 和 Unity 的联系

`Flyweight_Tree` 里用 `sharedMesh` / `sharedMaterial`，这正是享元模式在 Unity 里的体现——多个对象共享同一份 mesh/material 资产。

## 注意

- 内置渲染管线用 `Standard` shader；URP/HDRP 需换成对应 shader（如 `Universal Render Pipeline/Lit`）
