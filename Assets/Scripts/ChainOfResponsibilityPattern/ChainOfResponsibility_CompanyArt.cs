using UnityEngine;

public class ChainOfResponsibility_CompanyArt : ChainOfResponsibility_CompanyHandler
{

    public override void HandlerRequest(string info)
    {
        if (info == "面试美术新人")
        {
            Debug.Log("主美负责面试美术新人.");
        }
        else if (NextHandler != null)
        {
            NextHandler.HandlerRequest(info);
        }
    }
}
