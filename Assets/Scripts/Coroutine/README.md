# 协程 vs Invoke + 循环可暂停

## 文件说明

| 文件 | 内容 |
|---|---|
| `Coroutine_InvokeCompare.cs` | Invoke / InvokeRepeating / CancelInvoke 演示 |
| `Coroutine_LoopPause.cs` | 循环 + 暂停（三种实现方式） |
| `Coroutine_LoopPause_Demo.cs` | 演示入口 |

## 协程 vs Invoke 对比

| | 协程 | Invoke |
|---|---|---|
| 指定方法 | 方法引用（类型安全） | 字符串方法名（拼错风险） |
| 带参数 | ✅ | ❌（只能无参） |
| 延迟调用 | `yield return WaitForSeconds` | `Invoke` |
| 周期调用 | `while + yield` | `InvokeRepeating` |
| 暂停/恢复 | ✅ | ❌（只能取消） |
| 条件等待 | ✅（WaitUntil/WaitWhile） | ❌ |
| 嵌套 | ✅ | ❌ |
| 物体销毁 | 自动停止 | 自动取消 |

**结论**：Invoke 只适合"简单的延迟/周期调用"；需要暂停、带参、条件等待，一律用协程。

## 循环 + 暂停的实现

核心 = **bool 暂停标志 + 循环里检查**。

三种方式：

```csharp
// 方式1：内层 while（直观）
while (true)
{
    while (_isPaused) yield return null;   // 暂停时空转
    DoWork();
    yield return new WaitForSeconds(0.5f);
}

// 方式2：WaitWhile（简洁）
while (true)
{
    yield return new WaitWhile(() => _isPaused);
    DoWork();
    yield return new WaitForSeconds(0.5f);
}

// 方式3：每帧检查（暂停立即生效，计时器冻结）
float timer = 0;
while (true)
{
    yield return null;
    if (_isPaused) continue;     // 暂停跳过
    timer += Time.deltaTime;
    if (timer >= 0.5f) { timer = 0; DoWork(); }
}
```

## 三种方式的区别

- **方式1/2**：暂停在"下一次循环开始前"生效（如果正在 WaitForSeconds 中，要等它结束）
- **方式3**：暂停"立即"生效（每帧检查），且暂停期间计时器冻结（不会把暂停时间算进去）
