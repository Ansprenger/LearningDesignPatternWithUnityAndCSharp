using UnityEngine;

public class Composite_Client : MonoBehaviour {

    private GameObject prefab_PlayerA;
    private GameObject prefab_PlayerB;
    private GameObject prefab_PlayerC;

	void Start () {
        prefab_PlayerA = Resources.Load<GameObject>("CompositePattern/PlayerA");
        prefab_PlayerB = Resources.Load<GameObject>("CompositePattern/PlayerB");
        prefab_PlayerC = Resources.Load<GameObject>("CompositePattern/PlayerC");

        Composite_PlayerA p1 = GameObject.Instantiate<GameObject>(prefab_PlayerA).GetComponent<Composite_PlayerA>();
        p1.name = "p1";
        p1.InitPlayer(100);
        Debug.Log("p1角色的生命值:" + p1.GetHP());

        Composite_PlayerB p2 = GameObject.Instantiate<GameObject>(prefab_PlayerB).GetComponent<Composite_PlayerB>();
        p2.name = "p2";
        p2.InitPlayer(110);

        Composite_PlayerC p3 = GameObject.Instantiate<GameObject>(prefab_PlayerC).GetComponent<Composite_PlayerC>();
        p3.name = "p3";
        p3.InitPlayer(120);

        Composite_PlayerA p4 = GameObject.Instantiate<GameObject>(prefab_PlayerA).GetComponent<Composite_PlayerA>();
        p4.name = "p4";
        p4.InitPlayer(100);

        Composite_PlayerB p5 = GameObject.Instantiate<GameObject>(prefab_PlayerB).GetComponent<Composite_PlayerB>();
        p5.name = "p5";
        p5.InitPlayer(110);

        Composite_PlayerC p6 = GameObject.Instantiate<GameObject>(prefab_PlayerC).GetComponent<Composite_PlayerC>();
        p6.name = "p6";
        p6.InitPlayer(120);

        Composite_Team teamA = new GameObject("TeamA").AddComponent<Composite_Team>();
        teamA.Add(p1);
        teamA.Add(p2);
        Debug.Log("TeamA团队是生命值:" + teamA.GetHP());

        Composite_Team teamB = new GameObject("TeamB").AddComponent<Composite_Team>();
        teamB.Add(p3);
        teamB.Add(p4);

        Composite_Team teamC = new GameObject("TeamC").AddComponent<Composite_Team>();
        teamC.Add(p5);
        teamC.Add(p6);

        Composite_Team teamD = new GameObject("TeamD").AddComponent<Composite_Team>();
        teamD.Add(teamA);
        teamD.Add(teamB);
        teamD.Add(teamC);

        Composite_PlayerA monkey = GameObject.Instantiate<GameObject>(prefab_PlayerA).GetComponent<Composite_PlayerA>();
        monkey.name = "monkey";
        monkey.InitPlayer(100);

        Composite_Team teamE = new GameObject("TeamE").AddComponent<Composite_Team>();
        teamE.Add(monkey);
        teamE.Add(teamD);
        //teamE.Remove(monkey);
        Debug.Log("teamE（整棵树）总生命值:" + teamE.GetHP());
    }
}
