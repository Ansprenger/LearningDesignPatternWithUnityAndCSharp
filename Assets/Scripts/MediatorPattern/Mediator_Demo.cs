using UnityEngine;

public class Mediator_Demo : MonoBehaviour {

	void Start () {

        Mediator_RPGMediator mediator = new Mediator_RPGMediator();

        Mediator_RPGPlayer monkey = new Mediator_RPGPlayer("Monkey", 100, 5, mediator);
        Mediator_RPGBoss boss = new Mediator_RPGBoss("Unity3D", 200, 10, mediator);

        mediator.RPGPlayer = monkey;
        mediator.RPGBoss = boss;

        Debug.Log(monkey.ToString());
        Debug.Log(boss.ToString());

        monkey.Attack();
        boss.Attack();
        monkey.Attack();
        monkey.Attack();
        monkey.Attack();
	}
	

}
