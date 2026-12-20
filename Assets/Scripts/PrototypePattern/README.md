# 原型模式（Prototype Pattern）示例

## 文件说明

| 文件 | 角色 | 说明 |
|---|---|---|
| `Prototype_Enemy.cs` | 抽象原型 | 定义字段 + 浅拷贝/深拷贝 + 抽象 Clone |
| `Prototype_Slime.cs` | 具体原型 | 史莱姆模板 |
| `Prototype_Goblin.cs` | 具体原型 | 哥布林模板 |
| `Prototype_EnemyManager.cs` | 客户端 | 演示克隆 + 浅/深拷贝区别 |

## 集成步骤

1. 把 4 个 `.cs` 文件复制进项目 `Assets` 下任意目录
2. 场景里建一个空 GameObject，挂 `Prototype_EnemyManager`
3. 点 Play

## 操作

| 按键 | 效果 |
|---|---|
| 1 | 克隆史莱姆原型 → 微调成"精英史莱姆"（hp=500） |
| 2 | 克隆哥布林原型 → 微调 hp=800 |
| 3 | 演示浅拷贝（污染原型）vs 深拷贝（互不影响） |

## 核心知识点

- **原型模式**：通过 `Clone()` 复制已有对象，而不是 `new`
- **浅拷贝**（`MemberwiseClone`）：引用类型字段只复制引用 → 共享，改克隆会污染原型
- **深拷贝**：递归复制引用字段 → 独立，互不影响
- 例子中 `skills`（`List<string>`）是引用类型字段，用来直观看到深浅拷贝的差别
