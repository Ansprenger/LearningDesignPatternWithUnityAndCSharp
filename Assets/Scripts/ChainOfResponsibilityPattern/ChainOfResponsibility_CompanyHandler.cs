using UnityEngine;

public abstract class ChainOfResponsibility_CompanyHandler : MonoBehaviour {

    private ChainOfResponsibility_CompanyHandler nextHandler;

    public ChainOfResponsibility_CompanyHandler NextHandler
    {
        get { return nextHandler; }
        set { nextHandler = value; }
    }

    public abstract void HandlerRequest(string info);
}
