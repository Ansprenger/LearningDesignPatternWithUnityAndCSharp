# 观察者模式（委托事件版）示例

## 文件说明

| 文件 | 角色 | 说明 |
|---|---|---|
| `Observer_Player.cs` | 主题 | 声明 event，状态变化时 Invoke |
| `Observer_HealthBar.cs` | 观察者 | 订阅血量变化 |
| `Observer_Audio.cs` | 观察者 | 订阅血量变化 + 死亡 |
| `Observer_GameManager.cs` | 观察者 | 订阅死亡 |
| `Observer_Demo.cs` | 客户端 | 按空格扣血 |

## 集成步骤

1. 复制所有 `.cs` 进项目
2. 场景建一个 Player 物体，挂 `Observer_Player`
3. 建 4 个空物体，分别挂 `Observer_HealthBar` / `Observer_Audio` / `Observer_GameManager` / `Observer_Demo`
4. 每个观察者和 Demo 的 Inspector 里，把 Player 物体拖到 `_player` 字段
5. Play，按空格

## 观察结果

按空格扣血，Console 依次输出：
- [玩家] 受到 25 点伤害...
- [血条UI] 刷新血条...
- [音效] 播放受击音效...

血量扣到 0 时，还会触发 [游戏管理] 玩家死亡。

## 核心知识点

1. `event` 关键字：外部只能 `+=` / `-=`，不能直接赋值或调用
2. `Action` / `Action<T>`：C# 内置委托类型
3. `?.Invoke()`：null 条件调用，没订阅者也不报错
4. **OnEnable 订阅 / OnDisable 退订**：成对出现，防止内存泄漏

## 最大的坑：忘记退订

如果只 `+=` 不 `-=`，观察者销毁后，主题仍持有它的引用 → 内存泄漏 + 幽灵调用。
所以 `OnEnable` / `OnDisable` 必须成对。

## event 版 vs List<Observer> 版

- List 版：手动维护列表、手动遍历、手动判空
- event 版：C# 内置，`+=`/`-=` 订阅退订，`?.Invoke()` 安全发布，更简洁更安全
