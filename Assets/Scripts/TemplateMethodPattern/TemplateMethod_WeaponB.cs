using UnityEngine;

/// <summary>
/// 具体类：武器B（霰弹枪）。
/// 实现自己的音效/特效/后坐力，不重写钩子（走默认空实现）。
/// </summary>
public class TemplateMethod_WeaponB : TemplateMethod_Weapon
{
    protected override string GetAudioPath()
    {
        return "TemplateMethodPattern/Audio_B";
    }

    protected override void PlayMuzzleEffect()
    {
        Debug.Log("武器B: 播放霰弹散射特效");
    }

    protected override void PlayRecoil()
    {
        Debug.Log("武器B: 大幅后坐力");
    }

    // 武器B 不重写 OnFired，走基类默认（什么都不做）
}
