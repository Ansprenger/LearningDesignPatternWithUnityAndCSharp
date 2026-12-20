using System.Collections;
using UnityEngine;

/// <summary>
/// 循环执行 + 可暂停的协程。
/// 核心：用一个 bool 暂停标志，循环里检查它。
/// </summary>
public class Coroutine_LoopPause : MonoBehaviour
{
    private bool _isPaused = false;
    private Coroutine _loopCoroutine;

    // ===== 对外控制方法 =====

    public void StartLoop()
    {
        if (_loopCoroutine == null)
            _loopCoroutine = StartCoroutine(Loop_Version2());   // 可换成 Version1
    }

    public void Pause()  => _isPaused = true;    // 暂停
    public void Resume() => _isPaused = false;   // 恢复
    public void Stop()
    {
        if (_loopCoroutine != null)
        {
            StopCoroutine(_loopCoroutine);
            _loopCoroutine = null;
            Debug.Log("[循环] 已停止");
        }
    }

    // ===== 方式 1：内层 while 检查暂停标志（最直观） =====
    private IEnumerator Loop_Version1()
    {
        while (true)
        {
            // 暂停时在这里"空转"，每帧检查，直到恢复
            while (_isPaused)
                yield return null;

            Debug.Log("[方式1] 循环工作，时间=" + Time.time);
            yield return new WaitForSeconds(0.5f);
        }
    }

    // ===== 方式 2：WaitWhile 实现暂停（更简洁） =====
    private IEnumerator Loop_Version2()
    {
        while (true)
        {
            yield return new WaitWhile(() => _isPaused);   // 暂停时在这里等待

            Debug.Log("[方式2] 循环工作，时间=" + Time.time);
            yield return new WaitForSeconds(0.5f);
        }
    }

    // ===== 方式 3：每帧检查（暂停"立即"生效，更精细） =====
    private float _timer = 0f;

    private IEnumerator Loop_Version3()
    {
        while (true)
        {
            yield return null;   // 每帧执行

            if (_isPaused) continue;   // 暂停时跳过，计时器冻结

            _timer += Time.deltaTime;
            if (_timer >= 0.5f)
            {
                _timer = 0f;
                Debug.Log("[方式3] 循环工作，时间=" + Time.time);
            }
        }
    }
}
