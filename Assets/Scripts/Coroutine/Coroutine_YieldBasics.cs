using System.Collections;
using UnityEngine;

/// <summary>
/// 协程基础 yield 指令演示（1~5）。
/// 每个方法演示一种 yield 指令。
/// </summary>
public class Coroutine_YieldBasics : MonoBehaviour
{
    // ① yield return null：等一帧
    public IEnumerator WaitOneFrame()
    {
        Debug.Log("[等一帧] 开始，第 " + Time.frameCount + " 帧");
        yield return null;   // 暂停，下一帧继续
        Debug.Log("[等一帧] 恢复，第 " + Time.frameCount + " 帧");
    }

    // ② WaitForSeconds：等 N 秒（受 Time.timeScale 影响）
    public IEnumerator WaitSeconds()
    {
        Debug.Log("[WaitForSeconds] 开始: " + Time.time);
        yield return new WaitForSeconds(2f);
        Debug.Log("[WaitForSeconds] 结束: " + Time.time);   // Time.time 会 +2
    }

    // ③ WaitForSecondsRealtime：等 N 秒（不受 timeScale 影响，暂停也计时）
    public IEnumerator WaitSecondsRealtime()
    {
        Debug.Log("[Realtime] 开始等待真实 2 秒");
        yield return new WaitForSecondsRealtime(2f);
        Debug.Log("[Realtime] 真实 2 秒结束（即使 timeScale=0 也会继续）");
    }

    // ④ WaitForEndOfFrame：等这一帧渲染完
    public IEnumerator WaitEndOfFrame()
    {
        Debug.Log("[帧尾] 开始");
        yield return new WaitForEndOfFrame();
        Debug.Log("[帧尾] 这一帧渲染完了（LateUpdate 之后）");
    }

    // ⑤ WaitForFixedUpdate：等下一次物理更新
    public IEnumerator WaitFixedUpdate()
    {
        Debug.Log("[物理帧] 开始");
        yield return new WaitForFixedUpdate();
        Debug.Log("[物理帧] 下一次 FixedUpdate 过了");
    }
}
