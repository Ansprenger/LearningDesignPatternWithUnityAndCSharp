using UnityEngine;

/// <summary>
/// 抽象类（模板）：定义"开火"的固定骨架（模板方法 Fire）。
/// 骨架顺序固定：播放音效 → 枪口特效 → 后坐力 → 钩子。
/// 子类只能"填空"（实现抽象步骤），不能改变顺序。
/// </summary>
public abstract class TemplateMethod_Weapon : MonoBehaviour
{
    private AudioClip _weaponAudio;

    void Start()
    {
        string path = GetAudioPath();                    // 抽象步骤：子类提供音效路径
        _weaponAudio = Resources.Load<AudioClip>(path);  // 加载音效
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
            Fire();   // 触发模板方法
    }

    /// <summary>
    /// 模板方法：固定骨架。顺序不可变，子类只能实现其中的步骤。
    /// </summary>
    public void Fire()
    {
        PlayAudio();          // ① 固定步骤（基类实现，子类不改）
        PlayMuzzleEffect();   // ② 抽象步骤（子类实现）
        PlayRecoil();         // ③ 抽象步骤（子类实现）
        OnFired();            // ④ 钩子步骤（子类可选重写）
    }

    // ===== 固定步骤（基类实现，子类不能改）=====
    private void PlayAudio()
    {
        if (_weaponAudio == null)
        {
            Debug.LogWarning(GetType().Name + ": 音效未找到，请确认音频文件放在 Resources 文件夹");
            return;
        }
        AudioSource.PlayClipAtPoint(_weaponAudio, transform.position);
        Debug.Log(GetType().Name + ": 播放音效");
    }

    // ===== 抽象步骤（子类必须实现）=====
    protected abstract string GetAudioPath();
    protected abstract void PlayMuzzleEffect();
    protected abstract void PlayRecoil();

    // ===== 钩子步骤（子类可选重写，默认什么都不做）=====
    protected virtual void OnFired() { }
}
