using UnityEngine;

/// <summary>
/// 循环 + 暂停 演示。
/// 按键：
///   Space = 开始循环
///   P = 暂停
///   R = 恢复
///   E = 停止
/// </summary>
public class Coroutine_LoopPause_Demo : MonoBehaviour
{
    private Coroutine_LoopPause _loop;

    void Start()
    {
        _loop = gameObject.AddComponent<Coroutine_LoopPause>();
        Debug.Log("Space=开始  P=暂停  R=恢复  E=停止");
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space)) _loop.StartLoop();
        if (Input.GetKeyDown(KeyCode.P))     _loop.Pause();
        if (Input.GetKeyDown(KeyCode.R))     _loop.Resume();
        if (Input.GetKeyDown(KeyCode.E))     _loop.Stop();
    }
}
