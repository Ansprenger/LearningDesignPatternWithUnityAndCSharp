# 访问者模式（Visitor Pattern）示例：装备属性计算

## 文件说明

| 文件 | 角色 | 说明 |
|---|---|---|
| `IVisitor.cs` | 抽象访问者 | 为每种元素声明 Visit |
| `Visitor_Equipment.cs` | 抽象元素 | Accept 方法 |
| `Visitor_Weapon/Armor/Accessory.cs` | 具体元素 | 装备 |
| `Visitor_AttackCalculator.cs` | 具体访问者 | 算攻击力 |
| `Visitor_PriceCalculator.cs` | 具体访问者 | 算价格 |
| `Visitor_Demo.cs` | 客户端 | 演示 |

## 集成步骤

1. 复制所有 `.cs` 进项目
2. 场景建空物体，挂 `Visitor_Demo`
3. Play，Console 输出攻击力和价格

## 核心：双重分派

```csharp
// 客户端：
element.Accept(visitor);
//   ↓ 第一次分派：根据 element 的实际类型（Weapon/Armor/Accessory）调用对应 Accept

// element.Accept 内部：
visitor.Visit(this);
//   ↓ 第二次分派：this 是具体类型，根据 visitor + this 调用对应 Visit 重载
```

两次分派共同决定了"执行哪个 Visit 方法"——这是访问者模式的核心机制。

## 核心价值 vs 代价

| | 说明 |
|---|---|
| ✅ 加新操作容易 | 加"算总重量"只需加一个 Visitor，不改装备类 |
| ❌ 加新元素难 | 加"坐骑"要改 IVisitor 接口 + 所有具体 Visitor |

## 何时用

- 元素类型**稳定**（装备种类固定），操作**频繁增加** → 用访问者
- 元素类型**频繁增加** → 别用（改所有 Visitor）

## 游戏应用

- 装备/技能统一计算（攻击力、价格、重量）
- 场景对象遍历（序列化、渲染统计、碰撞检测）
- AST 语法树处理（技能公式解析）
