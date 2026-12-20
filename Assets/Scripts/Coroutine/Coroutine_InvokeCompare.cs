using UnityEngine;

/// <summary>
/// Invoke 类方法演示：Invoke / InvokeRepeating / CancelInvoke。
/// 用于和协程对比。
/// </summary>
public class Coroutine_InvokeCompare : MonoBehaviour
{
    void Start()
    {
        // 延迟 2 秒后调用一次
        Invoke("DelayMethod", 2f);

        // 延迟 1 秒后第一次调用，之后每 0.5 秒重复
        InvokeRepeating("RepeatMethod", 1f, 0.5f);
    }

    void Update()
    {
        // 按 C：取消所有 Invoke
        if (Input.GetKeyDown(KeyCode.C))
        {
            CancelInvoke();
            Debug.Log("[Invoke] 取消了所有 Invoke");
        }
    }

    void DelayMethod()
    {
        Debug.Log("[Invoke] 延迟 2 秒后调用了一次");
    }

    void RepeatMethod()
    {
        Debug.Log("[InvokeRepeating] 周期性调用，时间=" + Time.time);
    }
}
