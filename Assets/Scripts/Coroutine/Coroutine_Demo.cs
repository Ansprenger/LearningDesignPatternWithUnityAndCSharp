using System.Collections;
using UnityEngine;

/// <summary>
/// 协程总演示：按数字键触发各种 yield 指令。
/// </summary>
public class Coroutine_Demo : MonoBehaviour
{
    private Coroutine_YieldBasics _basics;
    private Coroutine_YieldAdvanced _advanced;
    private Coroutine_CustomYield _custom;

    void Start()
    {
        _basics = gameObject.AddComponent<Coroutine_YieldBasics>();
        _advanced = gameObject.AddComponent<Coroutine_YieldAdvanced>();
        _custom = gameObject.AddComponent<Coroutine_CustomYield>();
        ShowHelp();
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Alpha1)) StartCoroutine(_basics.WaitOneFrame());
        if (Input.GetKeyDown(KeyCode.Alpha2)) StartCoroutine(_basics.WaitSeconds());
        if (Input.GetKeyDown(KeyCode.Alpha3)) StartCoroutine(_basics.WaitSecondsRealtime());
        if (Input.GetKeyDown(KeyCode.Alpha4)) StartCoroutine(_basics.WaitEndOfFrame());
        if (Input.GetKeyDown(KeyCode.Alpha5)) StartCoroutine(_basics.WaitFixedUpdate());
        if (Input.GetKeyDown(KeyCode.Alpha6)) StartCoroutine(_advanced.ParentCoroutine());
        if (Input.GetKeyDown(KeyCode.Alpha7)) StartCoroutine(_advanced.WaitUntilHpFull());
        if (Input.GetKeyDown(KeyCode.Alpha8)) _advanced.StartLoop();
        if (Input.GetKeyDown(KeyCode.Alpha9)) _advanced.StopLoop();
        if (Input.GetKeyDown(KeyCode.Alpha0)) StartCoroutine(_custom.WaitFrameCount(Time.frameCount + 60));
        if (Input.GetKeyDown(KeyCode.T)) Time.timeScale = Time.timeScale == 0 ? 1 : 0;   // 暂停/恢复
        if (Input.GetKeyDown(KeyCode.I)) _advanced.isInvincible = !_advanced.isInvincible; // 切换无敌
    }

    void ShowHelp()
    {
        Debug.Log("========== 协程演示按键 ==========");
        Debug.Log("1 = 等一帧(null)        2 = WaitForSeconds(2秒)");
        Debug.Log("3 = WaitForSecondsRealtime(2秒)");
        Debug.Log("4 = WaitForEndOfFrame   5 = WaitForFixedUpdate");
        Debug.Log("6 = 协程嵌套            7 = WaitUntil(HP回满)");
        Debug.Log("8 = 开始循环协程        9 = 停止循环协程");
        Debug.Log("0 = 自定义yield(等60帧)");
        Debug.Log("T = 切换 timeScale(暂停)  I = 切换无敌(演示WaitWhile)");
        Debug.Log("==================================");
    }
}
