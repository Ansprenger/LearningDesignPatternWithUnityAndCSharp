# 适配器模式（Adapter Pattern）示例：游戏接广告 SDK

## 文件说明

| 文件 | 角色 | 说明 |
|---|---|---|
| `IAdService.cs` | Target（目标接口） | 业务代码依赖的接口 |
| `Adapter_PangleSDK.cs` | Adaptee 1 | 模拟穿山甲 SDK（接口固定不可改） |
| `Adapter_AdmobSDK.cs` | Adaptee 2 | 模拟 Admob SDK（接口和穿山甲完全不同） |
| `Adapter_PangleAdapter.cs` | Adapter 1 | 把穿山甲适配成 IAdService |
| `Adapter_AdmobAdapter.cs` | Adapter 2 | 把 Admob 适配成 IAdService |
| `Adapter_AdManager.cs` | Client | 业务代码，只依赖 IAdService |

## 集成步骤

1. 复制所有 `.cs` 进项目
2. 场景建空物体，挂 `Adapter_AdManager`
3. Play

## 操作

| 按键 | 效果 |
|---|---|
| R | 播放激励视频 |
| I | 播放插屏广告 |

## 核心演示：换 SDK 不改业务代码

1. 在 `Adapter_AdManager` 的 Inspector 里，把 `_sdkType` 从 `Admob` 改成 `Pangle`
2. 再按 R / I，观察 Console 输出从 `[Admob]` 变成 `[穿山甲]`
3. **业务代码（Update 里的调用）一行都没改**——这就是适配器模式的价值

## 为什么这样设计

- 两个 SDK 的方法名完全不同（`ShowReward` vs `PlayRewardAd`），接口不兼容
- 每个 Adapter 都实现 `IAdService`，把各自 SDK 的调用"翻译"成统一接口
- 业务代码只面对 `IAdService`，换 SDK 只换 Adapter
