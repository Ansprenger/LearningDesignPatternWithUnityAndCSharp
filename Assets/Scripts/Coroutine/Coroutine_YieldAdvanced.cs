using System.Collections;
using UnityEngine;

/// <summary>
/// 协程进阶：嵌套、WaitUntil/WaitWhile、循环协程管理。
/// </summary>
public class Coroutine_YieldAdvanced : MonoBehaviour
{
    public int hp = 100;
    public int maxHp = 100;
    public bool isInvincible = false;

    // ⑥ 协程嵌套：等另一个协程执行完
    public IEnumerator ParentCoroutine()
    {
        Debug.Log("[嵌套] 父协程开始");
        yield return StartCoroutine(ChildCoroutine());   // 暂停，等子协程完成
        Debug.Log("[嵌套] 子协程完成，父协程继续");
    }

    private IEnumerator ChildCoroutine()
    {
        yield return new WaitForSeconds(1f);
        Debug.Log("[嵌套] 子协程执行中...");
    }

    // ⑦ WaitUntil：直到条件为 true 才继续
    public IEnumerator WaitUntilHpFull()
    {
        Debug.Log("[WaitUntil] 等待 HP 回满...");
        yield return new WaitUntil(() => hp >= maxHp);
        Debug.Log("[WaitUntil] HP 回满了！");
    }

    // ⑧ WaitWhile：当条件为 true 时一直等，false 才继续
    public IEnumerator WaitWhileInvincible()
    {
        Debug.Log("[WaitWhile] 等待无敌结束...");
        yield return new WaitWhile(() => isInvincible);
        Debug.Log("[WaitWhile] 无敌结束了");
    }

    // ⑨ 循环协程 + 启动/停止管理
    private Coroutine _loopCoroutine;

    public void StartLoop()
    {
        if (_loopCoroutine == null)
            _loopCoroutine = StartCoroutine(LoopCoroutine());
    }

    public void StopLoop()
    {
        if (_loopCoroutine != null)
        {
            StopCoroutine(_loopCoroutine);   // 用协程引用停止（推荐，比字符串安全）
            _loopCoroutine = null;
            Debug.Log("[循环协程] 已停止");
        }
    }

    private IEnumerator LoopCoroutine()
    {
        while (true)
        {
            Debug.Log("[循环协程] 每 0.5 秒打印一次");
            yield return new WaitForSeconds(0.5f);
        }
    }
}
