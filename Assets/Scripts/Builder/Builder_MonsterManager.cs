using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Builder_MonsterManager : MonoBehaviour {

	void Start () {
	}
	

	void Update () {
        if(Input.GetKeyDown(KeyCode.Space)){
            Builder_Director director = new Builder_Director();
            //Builder builder = new MonsterBuilder(1, "BaiDu", 888);
            Builder_Builder builder = new Builder_BossBuilder(2, "QQ", 99999999);
            director.Construct(builder);
            GameObject monster = builder.GetResult();
            Builder_Monster m1 = monster.GetComponent<Builder_Monster>();

            m1.PlayAudios();
            m1.ShowBloodBar();
            m1.ShowEffects();
        }
		
	}
}
