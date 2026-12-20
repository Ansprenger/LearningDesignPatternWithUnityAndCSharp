using UnityEngine;

/// <summary>
/// 具体类：武器A（步枪）。
/// 只实现抽象步骤（填空），不改骨架顺序。
/// </summary>
public class TemplateMethod_WeaponA : TemplateMethod_Weapon
{
    protected override string GetAudioPath()
    {
        return "TemplateMethodPattern/Audio_A";
    }

    protected override void PlayMuzzleEffect()
    {
        Debug.Log("武器A: 播放枪口火花特效");
    }

    protected override void PlayRecoil()
    {
        Debug.Log("武器A: 小幅后坐力");
    }

    // 可选：重写钩子，开火后额外做点事
    protected override void OnFired()
    {
        Debug.Log("武器A: 弹壳弹出");
    }
}
