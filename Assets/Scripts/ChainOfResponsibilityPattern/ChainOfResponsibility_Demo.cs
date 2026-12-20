using UnityEngine;

public class ChainOfResponsibility_Demo : MonoBehaviour {

    private ChainOfResponsibility_CompanyManager manager;

	void Start () {
        manager = gameObject.GetComponent<ChainOfResponsibility_CompanyManager>();
        //manager.Handler("代码有BUG");
	}
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
            manager.Handler("代码有BUG");   // 会依次经过 Boss → Unity → 被程序员处理
    }
}
