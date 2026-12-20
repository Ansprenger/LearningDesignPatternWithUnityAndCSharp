using System.Collections;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.SceneManagement;

/// <summary>
/// 自定义 yield 指令 + 异步操作（网络、场景加载）。
/// </summary>
public class Coroutine_CustomYield : MonoBehaviour
{
    // ⑩ 自定义 yield 指令：等到指定帧数
    public IEnumerator WaitFrameCount(int targetFrame)
    {
        Debug.Log("[自定义] 等待到第 " + targetFrame + " 帧（当前 " + Time.frameCount + "）");
        yield return new CustomYield_WaitForFrame(targetFrame);
        Debug.Log("[自定义] 到了第 " + Time.frameCount + " 帧");
    }

    // ⑪ 异步网络请求（UnityWebRequest）
    // 注意：需要真实可访问的 URL，这里只作参考用法
    public IEnumerator DownloadText(string url)
    {
        using (UnityWebRequest req = UnityWebRequest.Get(url))
        {
            yield return req.SendWebRequest();   // 等网络请求完成
            if (req.result == UnityWebRequest.Result.Success)
                Debug.Log("[网络] 下载成功: " + req.downloadHandler.text);
            else
                Debug.LogError("[网络] 下载失败: " + req.error);
        }
    }

    // ⑫ 异步加载场景（AsyncOperation）
    // 注意：需要场景在 Build Settings 里
    public IEnumerator LoadSceneAsync(string sceneName)
    {
        AsyncOperation op = SceneManager.LoadSceneAsync(sceneName);
        op.allowSceneActivation = false;   // 先不激活场景

        while (op.progress < 0.9f)          // 进度 0 ~ 0.9
        {
            Debug.Log("[场景] 加载进度: " + (int)(op.progress * 100) + "%");
            yield return null;
        }

        Debug.Log("[场景] 加载完成，激活场景");
        op.allowSceneActivation = true;
    }
}

/// <summary>
/// 自定义 yield 指令：等到指定帧数。
/// 继承 CustomYieldInstruction，重写 keepWaiting（返回 true = 继续等）。
/// </summary>
public class CustomYield_WaitForFrame : CustomYieldInstruction
{
    private int _targetFrame;

    public CustomYield_WaitForFrame(int targetFrame)
    {
        _targetFrame = targetFrame;
    }

    public override bool keepWaiting => Time.frameCount < _targetFrame;   // 没到目标帧就一直等
}
