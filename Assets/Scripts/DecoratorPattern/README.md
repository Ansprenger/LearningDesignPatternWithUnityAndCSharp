# 装饰模式（Decorator Pattern）完整示例

## 文件说明

| 文件 | 角色 | 说明 |
|---|---|---|
| `IPlayerDisplay.cs` | 抽象组件接口 | Display + SetColor + SetScale |
| `Decorator_Player.cs` | 具体组件 | 玩家本体（挂场景里的 Player 上） |
| `Decorator_Decorator.cs` | 抽象装饰器 | 实现接口 + 持有被装饰对象 + 默认委托 |
| `Decorator_Fashion.cs` | 具体装饰器（透明） | 时装 = 改颜色 |
| `Decorator_Title.cs` | 具体装饰器（透明） | 称号 = 改大小 |
| `Decorator_PlayerDemo.cs` | 透明装饰演示 | 套娃嵌套 |
| `Decorator_SemiTransparentDemo.cs` | 半透明装饰演示 | 额外方法 + 下转型 |

## 集成步骤

1. 复制所有 `.cs` 进项目
2. 场景里建一个带 `MeshRenderer` 的物体，命名 `Player`，挂 `Decorator_Player`
3. 建两个空物体，分别挂 `Decorator_PlayerDemo`（透明版）和 `Decorator_SemiTransparentDemo`（半透明版）
4. Play

## 操作

| 场景 | 按键 | 效果 |
|---|---|---|
| 透明版 | 空格 | 再套一层时装（颜色变蓝），演示动态叠加 |
| 半透明版 | 1 | 下转型调 SetFashionId 换装 |

## 透明 vs 半透明

- **透明**：装饰器不加接口之外的方法，客户端只认接口，能无限嵌套
- **半透明**：装饰器额外加方法（SetFashionId），客户端要下转型才能调，不能无限嵌套
