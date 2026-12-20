using UnityEngine;

public class ChainOfResponsibility_CompanyUI : ChainOfResponsibility_CompanyHandler
{

    public override void HandlerRequest(string info)
    {
        if (info == "制作UI")
        {
            Debug.Log("UI工作人员使用PS制作UI.");
        }
        else if (info == "调整图标尺寸")
        {
            Debug.Log("UI工作人员调整图标尺寸.");
        }
        else if (NextHandler != null)
        {
            NextHandler.HandlerRequest(info);
        }
        else
        {
            Debug.Log("无人能处理该请求：" + info);   // 兜底提示
        }
    }
}
