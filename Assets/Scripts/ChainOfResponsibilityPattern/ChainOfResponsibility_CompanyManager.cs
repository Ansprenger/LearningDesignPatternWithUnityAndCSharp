using UnityEngine;

public class ChainOfResponsibility_CompanyManager : MonoBehaviour {

    private ChainOfResponsibility_CompanyBoss boss;
    private ChainOfResponsibility_CompanyUnity unity;
    private ChainOfResponsibility_CompanyArt art;
    private ChainOfResponsibility_CompanyUI ui;

	void Awake () {
        boss = GameObject.Find("Boss").GetComponent<ChainOfResponsibility_CompanyBoss>();
        unity = GameObject.Find("Unity").GetComponent<ChainOfResponsibility_CompanyUnity>();
        art = GameObject.Find("Art").GetComponent<ChainOfResponsibility_CompanyArt>();
        ui = GameObject.Find("UI").GetComponent<ChainOfResponsibility_CompanyUI>();

        boss.NextHandler = unity;
        unity.NextHandler = art;
        art.NextHandler = ui;

        //Handler("加薪");
	}

    public void Handler(string info)
    {
        boss.HandlerRequest(info);
    }

}
