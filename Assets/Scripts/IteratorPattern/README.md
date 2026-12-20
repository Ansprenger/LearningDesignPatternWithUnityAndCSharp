# 迭代器模式（Iterator Pattern）示例：自定义集合 + foreach

## 文件说明

| 文件 | 角色 | 说明 |
|---|---|---|
| `Iterator_Skill.cs` | 元素 | 技能 |
| `Iterator_SkillList.cs` | 聚合 Aggregate | 实现 IEnumerable，支持 foreach |
| `Iterator_Demo.cs` | 客户端 | 演示 foreach + 底层原理 |

## 集成步骤

1. 复制所有 `.cs` 进项目
2. 场景建空物体，挂 `Iterator_Demo`
3. Play，观察 Console

## 核心知识点

1. **foreach 底层就是迭代器**：
```csharp
foreach (var item in list) { ... }
// 等价于：
IEnumerator<T> it = list.GetEnumerator();
while (it.MoveNext()) { var item = it.Current; ... }
```

2. **IEnumerable = 集合**（有 GetEnumerator），**IEnumerator = 迭代器**（有 MoveNext/Current）

3. **yield return 是实现迭代器的语法糖**：每次 yield 暂停，下次从这继续

4. **为什么要自己实现迭代器**：
   - 自定义遍历顺序（螺旋、蛇形、六边形）
   - 过滤（只遍历符合条件的，如本例"已解锁"）
   - 隐藏内部结构（树/图/哈希表，客户端统一 foreach）

## 游戏应用

- 技能/背包/Buff 列表遍历
- 六边形/格子地图遍历（自定义顺序）
- 技能树、装备树遍历（树形结构）
