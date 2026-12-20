# 模板方法模式（Template Method）示例

## 文件说明

| 文件 | 角色 | 说明 |
|---|---|---|
| `TemplateMethod_Weapon.cs` | 抽象类（模板） | 定义固定骨架 Fire |
| `TemplateMethod_WeaponA.cs` | 具体类 | 步枪，实现抽象步骤 |
| `TemplateMethod_WeaponB.cs` | 具体类 | 霰弹枪，实现抽象步骤 |

## 集成步骤

1. 复制所有 `.cs` 进项目
2. 场景建两个空物体，分别挂 `TemplateMethod_WeaponA` 和 `TemplateMethod_WeaponB`
3. 可选：把 `Audio_A`、`Audio_B` 音频文件放 `Assets/Resources/` 下（没有也能看到特效/后坐力日志）
4. Play，按空格

## 观察结果

挂 WeaponA 按空格 → 音效 + 火花特效 + 小幅后坐力 + 弹壳弹出
挂 WeaponB 按空格 → 音效 + 散射特效 + 大幅后坐力（无弹壳，因为没重写钩子）

## 核心概念

`Fire()` 是**模板方法**，固定四步顺序：
1. `PlayAudio` —— 固定步骤（基类实现，子类不能改）
2. `PlayMuzzleEffect` —— 抽象步骤（子类必须实现）
3. `PlayRecoil` —— 抽象步骤（子类必须实现）
4. `OnFired` —— 钩子步骤（子类可选重写）

**骨架固定，步骤可变**：子类只能填空，不能改顺序。

## 模板方法 vs 策略模式

| | 模板方法 | 策略 |
|---|---|---|
| 复用方式 | 继承 | 组合 |
| 变什么 | 步骤（骨架固定） | 整个算法（整体可换） |
| 何时用 | 算法骨架固定、部分步骤可变 | 整个算法可替换 |
